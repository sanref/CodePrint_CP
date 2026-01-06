using System;
using System.IO;
using Volartec.Framework.Common;
using System.Security;
using System.Security.Permissions;

namespace Volartec.Framework.Data.Common
{
    /// <summary>
    /// Helper Class for file / folder management
    /// </summary>

    public static class FileHelper
    {
        /// <summary>
        /// ::{20D04FE0-3AEA-1069-A2D8-08002B30309D} is CLSID for MyPC Folder
        /// see more in https://autohotkey.com/docs/misc/CLSID-List.htm
        /// </summary>
        public const string FOLDER_LOAD = "::{20D04FE0-3AEA-1069-A2D8-08002B30309D}";
        public const string WEBFILE_FOLDER = @"\\tsclient\WebFile\";

        public static bool FileInUse(string filePath)
        {
            try
            {
                using (FileStream fs = File.Open(filePath, FileMode.Open, FileAccess.ReadWrite))
                {
                    fs.Close();
                }
                return false;
            }
            catch (Exception)
            {
                return true;
            }

        }

        public static string FindFile(string file)
        {
            string fileFound = string.Empty;
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                try
                {
                    foreach (string d in Directory.GetDirectories(drive.Name))
                    {
                        if (!d.Contains("$"))
                        {
                            foreach (string f in Directory.GetFiles(d, file, SearchOption.AllDirectories))
                            {
                                fileFound = f;
                                break;
                            }
                            if (!string.IsNullOrEmpty(fileFound))
                                break;
                        }
                    }
                }
                catch { }

                if (!string.IsNullOrEmpty(fileFound))
                    break;
            }

            return fileFound;
        }

        public static bool FileExist(string filePath)
        {
            try
            {
                return File.Exists(filePath);
            }
            catch (Exception)
            {
                return false;
            }

        }

        public static void ValidateAndCreateTempPath()
        {
            if (!Directory.Exists(AccessHelper.SW_DIR_TEMP))
                Directory.CreateDirectory(AccessHelper.SW_DIR_TEMP);
        }

        public static string CreateFileName(string name, string extension)
        {
            string fileName = string.Format("{0}_{1}_{2}", name.Replace(@"\", string.Empty), LoginInfo.Instance().UserName.Replace(@"\", string.Empty),  string.Format("{0:yyyMMddHHmmSS}", DateTime.Now));
            return string.Format("{0}{1}", fileName, extension).Replace("/", string.Empty).Replace(":", string.Empty).Replace("*", string.Empty).Replace("<", string.Empty).Replace(">", string.Empty).Replace("|", string.Empty).Replace(" ", string.Empty);
        }

		public static bool HasWriteAccessToFolder(string folderPath)
		{
			try
			{
				PermissionSet permissionSet = new PermissionSet(PermissionState.None);

				FileIOPermission writePermission = new FileIOPermission(FileIOPermissionAccess.Write, folderPath);

				permissionSet.AddPermission(writePermission);

				if (permissionSet.IsSubsetOf(AppDomain.CurrentDomain.PermissionSet))
				{
					return true;
				}
				else
				{
					return false;
				}
			}
			catch (UnauthorizedAccessException)
			{
				return false;
			}
		}
	}
}
