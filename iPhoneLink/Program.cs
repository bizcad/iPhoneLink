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
return ClipboardInteraction.TextTransfer.Run(args, receiveFromPhone: false);
