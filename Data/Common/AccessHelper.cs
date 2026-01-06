using Microsoft.Win32;
using System.Collections.Generic;
using System.IO;


namespace Volartec.Framework.Data.Common
{
    /// <summary>
    /// Helper Class for comunicate to Access
    /// </summary>
    public static class AccessHelper
    {
        public const string SW_DIR_PRODUCCION = @"C:\ALQUIMIA";
        public static string SW_DIR_TEMP = Path.GetTempPath();
        public const string KIOSK_FILE_NAME = "Kiosk.ade";
		public const string MTRANSFER_FILE_NAME = "M-Transfer.ade";
		public const string KIOSK_MODULE = "PK";
        public const string UDL_FILE = "Alquimia.UDL";
        public static string GetStartAccess()
        {
            bool existPath = false;
            string startAccess = (string)Registry.GetValue(@"HKEY_CLASSES_ROOT\Alquimia", "StartART", null);
            if (string.IsNullOrEmpty(startAccess))
            { 
                List<string> accessPath = new List<string>();
                
                accessPath.Add("C:\\Program Files\\Common Files\\Sagekey Software\\StartAccess3_2002.exe");
                accessPath.Add("C:\\Archivos de Programa\\Archivos Comunes\\Sagekey Software\\StartAccess3_2002.exe");
                accessPath.Add("C:\\Program Files (x86)\\Common Files\\Sagekey Software\\StartAccess3_2002.exe");
                accessPath.Add("C:\\Archivos de Programa (x86)\\Archivos Comunes\\Sagekey Software\\StartAccess3_2002.exe");
                foreach(string path in accessPath)
                {
                    if (File.Exists(path))
                    {
                        startAccess = path;
                        existPath = true;
                        break;
                    }
                }
            }
            else
                existPath = true;

            if (!existPath)
            {
                return FileHelper.FindFile("StartAccess3_2002.exe");
            }


            return startAccess;
        }

        public static string GetFreeConnection(string fileName)
        {
            int folderQty = GetCantCarpetasUser(fileName);
            string file;
            string folderOK = "000";
            for (int i = 1; i <= folderQty; i++)
            {
                file = SW_DIR_PRODUCCION + "\\User" + i.ToString("000") + "\\" + fileName;
                if (!FileHelper.FileInUse(file))
                {
                    folderOK = i.ToString("000");
                    break;
                }
            }
            return folderOK;
        }

        private static int GetCantCarpetasUser(string fileName)
        {
            bool ok = false;
            string file;
            int folderNumber = 0;
            do
            {
                folderNumber++;
                file = SW_DIR_PRODUCCION + "\\User" + folderNumber.ToString("000") + "\\" + fileName;
                if (!File.Exists(file))
                {
                    ok = true;
                }
                
            }
            while(!ok);
            
            return folderNumber;
        }
    }
}
