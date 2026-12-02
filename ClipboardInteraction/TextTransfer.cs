using System.ComponentModel;
using System.Text;
using System.Text.Json;

namespace ClipboardInteraction;

public static class TextTransfer
{
    public static int Run(string[] args, bool receiveFromPhone)
    {
        try
        {
            if (args.Length > 1)
            {
                throw new ArgumentException("Usage: application [configuration-file]");
            }

            string configPath = args.Length == 1 ? args[0] : Path.Combine(AppContext.BaseDirectory, "transfer-settings.json");
            TransferSettings? settings = JsonSerializer.Deserialize<TransferSettings>(File.ReadAllText(configPath));
            if (settings is null || string.IsNullOrWhiteSpace(settings.FilePath) || !Path.IsPathFullyQualified(settings.FilePath))
            {
                throw new ArgumentException("Configuration must contain an absolute FilePath.");
            }

            string filePath = Path.GetFullPath(settings.FilePath);
            if (receiveFromPhone)
            {
                string text = File.ReadAllText(filePath);
                if (string.IsNullOrWhiteSpace(text))
                {
                    throw new IOException("The phone text file is empty; the clipboard was not changed.");
                }

                WindowsClipboard.SetText(text);
                Console.WriteLine($"Copied text to clipboard from: {filePath}");
                Console.WriteLine(text);
            }
            else
            {
                string? text = WindowsClipboard.GetText();
                if (string.IsNullOrWhiteSpace(text))
                {
                    throw new IOException("The clipboard contains no non-empty text; the destination was not changed.");
                }

                WriteVerified(filePath, text.Trim());
                Console.WriteLine($"Saved clipboard text to: {filePath}");
                Console.WriteLine(text);
                Console.WriteLine("Wait for iCloud synchronization before opening the file on your phone.");
            }

            return 0;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or
            NotSupportedException or JsonException or Win32Exception or InvalidOperationException or OverflowException or System.Security.SecurityException)
        {
            Console.Error.WriteLine($"Failed: {ex.Message}");
            return 1;
        }
        finally
        {
            Thread.Sleep(TimeSpan.FromSeconds(3));
        }
    }

    public static void WriteVerified(string filePath, string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Text must not be empty or whitespace.", nameof(text));
        }

        if (!Path.IsPathFullyQualified(filePath))
        {
            throw new ArgumentException("The destination path must be absolute.", nameof(filePath));
        }

        string? directory = Path.GetDirectoryName(filePath);
        if (string.IsNullOrEmpty(directory) || string.IsNullOrEmpty(Path.GetFileName(filePath)))
        {
            throw new ArgumentException("Destination must name a file.", nameof(filePath));
        }

        string temporaryPath = Path.Combine(directory, $".iphonelink-{Guid.NewGuid():N}.tmp");
        bool temporaryCreated = false;
        try
        {
            using (FileStream temporary = new(temporaryPath, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
            {
                temporaryCreated = true;
                using (StreamWriter writer = new(temporary, new UTF8Encoding(false, true), leaveOpen: true))
                {
                    writer.Write(text);
                }

                temporary.Flush(flushToDisk: true);
                temporary.Position = 0;
                using StreamReader reader = new(temporary, new UTF8Encoding(false, true), detectEncodingFromByteOrderMarks: false, leaveOpen: true);
                if (!string.Equals(reader.ReadToEnd(), text, StringComparison.Ordinal))
                {
                    throw new IOException("Written text does not match the clipboard; the destination was not replaced.");
                }
            }

            File.Move(temporaryPath, filePath, overwrite: true);
            temporaryCreated = false;
        }
        finally
        {
            if (temporaryCreated)
            {
                try
                {
                    File.Delete(temporaryPath);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
                {
                    Console.Error.WriteLine($"Could not remove temporary file {temporaryPath}: {ex.Message}");
                }
            }
        }
    }

    private sealed record TransferSettings(string? FilePath);
}
