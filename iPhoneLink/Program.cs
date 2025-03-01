/* A program which is intended to sit on the Desktop
 *   and copy the contents of the clipboard to a file
 *   and save it to my iCloudDrive folder.
 *   
 *   The files in the iCloudDrive folder are automagically synced
 *   with the files app on my iPhone.  For short files the syncing is
 *   almost instantaneous.
 *   
 *   I could then use the iPhone hard push and copy the link and
 *   paste it into an iMessage.
 *   
 *   https://stackoverflow.com/questions/69690135/how-do-i-properly-use-clipboard-in-a-console-application
 *   https://github.com/MrM40/WitWinClipboard/tree/main
 *   
 */
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;

FileInfo info = new(@"E:\iCouldDrive\iCloudDrive\PCText.txt");
var link = ClipboardInteraction.WindowsClipboard.GetText();
if (link != null && link.Length > 0)
{
    string p = link.Trim();
    if (info.Exists)
    {
        info.Delete();
    }
    using StreamWriter writer = new(info.FullName);
    writer.Write(p);
    writer.Flush();
    writer.Close();
}
Console.WriteLine(link);
Thread.Sleep(500);
