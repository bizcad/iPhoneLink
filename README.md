# iPhoneLink

Windows console helpers for exchanging text with your iPhone through iCloud Drive:

- **iPhoneLink** writes trimmed clipboard text to `PCText.txt`, replacing the previous message.
- **FromiPhone** reads `iPhoneText.txt` and places its contents on the Windows clipboard.

## Build and run

Use Visual Studio with .NET 10 support, or the .NET 10 SDK (a compatible newer SDK also works):

```powershell
dotnet build G:\repos\iPhoneLink\iPhoneLink.sln
dotnet run --project G:\repos\iPhoneLink\iPhoneLink\iPhoneLink.csproj
```

Both utilities target .NET 10 LTS for Windows. Framework-dependent executables require the .NET 10 runtime.

## Settings and shortcuts

Each application's `transfer-settings.json` contains its absolute `FilePath`. Edit this file to match your iCloud Drive location; JSON uses doubled backslashes. The existing paths are retained as defaults and the destination directory must already exist.

Settings are copied beside the executable during build and publish. For a standalone installation, copy the complete published output, not just the executable. Point your desktop Utilities shortcut at the relevant executable. Settings are resolved beside it, independent of the shortcut's working directory. You can alternatively pass a configuration-file path as the only argument.

Editing the project settings and rebuilding can overwrite the output settings. For a published installation, edit the settings beside the published executable.

## Feedback and safety

Both utilities display the transferred text and pause for three seconds after success or an error. Exit code 0 means success; 1 means failure. Empty or non-text clipboard content is reported without overwriting the existing message. An empty incoming file is reported without changing the clipboard.

The sender writes UTF-8 without a byte-order mark to a temporary file in the destination directory, flushes it to disk, verifies the text, then replaces the destination. A failed write or replacement does not deliberately delete the old file. Filesystem and cloud-provider behavior still applies; this is not a versioned backup or a guarantee against power loss.

A successful local write does not guarantee iCloud synchronization has finished. Wait for synchronization before using the file on your phone. Clipboard text is displayed locally and may be sensitive; avoid sharing console output containing private messages.
