/* A program which is intended to sit on the Desktop
 *   and copy the contents of a file
 *   in the iCloudDrive folder and copies the contents to the clipboard.
 *   
 *   The files in the iCloudDrive folder are automagically synced
 *   with the files app on my iPhone.  For short files the syncing is
 *   almost instantaneous.
 *   
 *   I could then use the iPhone hard push and copy the link and
 *   paste it into a browser or something.
 *   
 *   https://stackoverflow.com/questions/69690135/how-do-i-properly-use-clipboard-in-a-console-application
 *   https://github.com/MrM40/WitWinClipboard/tree/main
 *   
 */

using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
FileInfo info = new(@"E:\iCouldDrive\iCloudDrive\iPhoneText.txt");
string contents = string.Empty;
if (info.Exists)
{
    using StreamReader reader = new(info.FullName);
    contents = reader.ReadToEnd();
    reader.Close();
    ClipboardInteraction.WindowsClipboard.SetText(contents);
    Console.WriteLine(contents);
    Thread.Sleep(1000);
}
else
{
    throw new FileNotFoundException(info.FullName);
}
