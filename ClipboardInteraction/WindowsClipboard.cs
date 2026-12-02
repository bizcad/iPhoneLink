using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace ClipboardInteraction
{
    public static class WindowsClipboard
    {
        const uint cfUnicodeText = 13;

        public static string? GetText()
        {
            TryOpenClipboard();

            return InnerGet();
        }

        public static void SetText(string text)
        {
            TryOpenClipboard();

            InnerSet(text);
        }

        static void InnerSet(string text)
        {
            IntPtr hGlobal = default;
            try
            {
                var bytes = checked((text.Length + 1) * 2);
                hGlobal = GlobalAlloc(0x0042, (nuint)bytes);

                if (hGlobal == default)
                {
                    ThrowWin32();
                }

                var target = GlobalLock(hGlobal);

                if (target == default)
                {
                    ThrowWin32();
                }

                try
                {
                    Marshal.Copy(text.ToCharArray(), 0, target, text.Length);
                }
                finally
                {
                    GlobalUnlock(target);
                }

                if (!EmptyClipboard())
                {
                    ThrowWin32();
                }

                if (SetClipboardData(cfUnicodeText, hGlobal) == default)
                {
                    ThrowWin32();
                }

                hGlobal = default;
            }
            finally
            {
                if (hGlobal != default)
                {
                    GlobalFree(hGlobal);
                }

                CloseClipboard();
            }
        }

        static string? InnerGet()
        {
            IntPtr handle = default;

            IntPtr pointer = default;
            try
            {
                if (!IsClipboardFormatAvailable(cfUnicodeText))
                {
                    return null;
                }

                handle = GetClipboardData(cfUnicodeText);
                if (handle == default)
                {
                    ThrowWin32();
                }

                pointer = GlobalLock(handle);
                if (pointer == default)
                {
                    ThrowWin32();
                }

                int size = checked((int)GlobalSize(handle));
                if (size == 0)
                {
                    ThrowWin32();
                }

                string text = Marshal.PtrToStringUni(pointer, size / 2) ?? string.Empty;
                int terminator = text.IndexOf('\0');
                return terminator >= 0 ? text[..terminator] : text;
            }
            finally
            {
                if (pointer != default)
                {
                    GlobalUnlock(handle);
                }

                CloseClipboard();
            }
        }

        static void TryOpenClipboard()
        {
            var num = 10;
            IntPtr owner = GetConsoleWindow();
            if (owner == default)
            {
                throw new InvalidOperationException("A console window is required to access the clipboard.");
            }

            while (true)
            {
                if (OpenClipboard(owner))
                {
                    break;
                }

                if (--num == 0)
                {
                    ThrowWin32();
                }

                Thread.Sleep(100);
            }
        }

        static void ThrowWin32()
        {
            throw new Win32Exception(Marshal.GetLastWin32Error());
        }

#pragma warning disable SYSLIB1054 // Use 'LibraryImportAttribute' instead of 'DllImportAttribute' to generate P/Invoke marshalling code at compile time
        [DllImport("User32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool IsClipboardFormatAvailable(uint format);

        [DllImport("User32.dll", SetLastError = true)]
        static extern IntPtr GetClipboardData(uint uFormat);

        [DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr SetClipboardData(uint uFormat, IntPtr data);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr GlobalLock(IntPtr hMem);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool GlobalUnlock(IntPtr hMem);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool OpenClipboard(IntPtr hWndNewOwner);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool CloseClipboard();

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool EmptyClipboard();

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern nuint GlobalSize(IntPtr hMem);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr GlobalAlloc(uint flags, nuint bytes);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr GlobalFree(IntPtr hMem);

        [DllImport("kernel32.dll")]
        static extern IntPtr GetConsoleWindow();
#pragma warning restore SYSLIB1054 // Use 'LibraryImportAttribute' instead of 'DllImportAttribute' to generate P/Invoke marshalling code at compile time
    }
}
