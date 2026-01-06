using System;
using System.Text;
using System.IO;
using Volartec.Framework.Common.Log4Net;

namespace Volartec.Framework.Common.Util
{
    public class TXTHelper
    {
        /// <summary>
        /// Crea y escribe un archivo plano
        /// </summary>
        /// <param name="fileName">Path y nombre del archivo</param>
        /// <param name="text">Texto a escribir en el archivo</param>
        /// <param name="existFile">Determina si se van a agregar datos al archivo. Si ya existe el archivo y
        ///     existFile es false, el archivo se sobrescribirá. Si ya existe el archivo y existFile
        ///     es true, los datos se anexarán al archivo. De lo contrario, se crea un nuevo
        ///     archivo. </param>
        public static void WriteFile(string fileName, string text, bool existFile, Encoding encoding)
        {
            //existFile = false  --> si el archivo no existe lo crea, si existe sobrescribe el mismo
            //existFile = true --> escribe en el archivo existente
            StreamWriter sr = new StreamWriter(fileName, existFile, encoding);

            text = text.Replace("\r\n", Environment.NewLine);
            sr.WriteLine(text);
            sr.Close();
        }

        public static void WriteFile(string fileName, string text, bool existFile)
        {
            WriteFile(fileName, text, existFile, System.Text.Encoding.Unicode);
        }

        /// <summary>
        /// Escribe un archivo plano existente
        /// </summary>
        /// <param name="fileName">Path y nombre del archivo</param>
        /// <param name="text">Texto a escribir en el archivo</param>
        public static void WriteFile(string fileName, string text)
        {
            WriteFile(fileName, text, true);
        }

        /// <summary>
        /// Lee el texto de un archivo plano existente
        /// </summary>
        /// <param name="fileName">Path y nombre del archivo</param>
        /// /// <returns>String con el texto del archivo</returns>
        public static string ReadFile(string fileName, Encoding encoding)
        {
            StreamReader sr = new StreamReader(fileName, encoding);
            string text = sr.ReadToEnd();
            return text;
        }

        public static string ReadFile(string fileName)
        {
            return ReadFile(fileName, System.Text.Encoding.Unicode);
        }

        /// <summary>
        /// Escribe una linea en un documento existente según el Level.
        /// </summary>
        /// <param name="level">Nivel del mensaje</param>
        /// <param name="text">Texto a escribir</param>
        /// <param name="fileName">Path y nombre del archivo</param>
        /// <param name="categoryValue">Cadena que se concatena al mensaje</param>
        /// <param name="listSeparator">Simbolo para separar lista</param>
        public static void LogLine(LogLevel level, string text, string fileName, string categoryValue, string listSeparator, Encoding encoding)
        {
            string quote = "\"";
            StreamWriter sw = new StreamWriter(fileName, true, encoding);

            if (string.IsNullOrEmpty(listSeparator))
                listSeparator = Globalization.Globalization.ListSeparator();

            string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + listSeparator;

            switch (level)
            {
                case LogLevel.Error:
                    line = line + quote + "ERR" + quote + listSeparator;
                    break;
                case LogLevel.Info:
                    line = line + quote + "INF" + quote + listSeparator;
                    break;
                case LogLevel.Warn:
                    line = line + quote + "WAR" + quote + listSeparator;
                    break;
                default:
                    break;
            }

            line = line + quote + categoryValue + quote + listSeparator + quote + text + quote;

            line = line.Replace("\r\n", Environment.NewLine);

            sw.WriteLine(line);
            sw.Close();
        }

        /// <summary>
        /// Verifica si existe el archivo y en ese caso renombra el mismo.
        /// </summary>
        /// <param name="fullFilePath">Ruta del archivo</param>
        public static void RenameExistentFile(string fullFilePath)
        {
            FileInfo fi = new FileInfo(fullFilePath);
            if (fi.Exists)
            {
                int index = 1;
                string path = fi.Directory.FullName;
                string fileName = fi.Name;
                string extension = fi.Extension;

                fileName = fileName.Replace(extension, string.Empty);

                string newName = Path.Combine(path, fileName + "_" + index.ToString() + extension);

                while (File.Exists(newName))
                {
                    index++;
                    newName = Path.Combine(path, fileName + "_" + index.ToString() + "." + extension);
                }

                File.Move(fullFilePath, newName);
            }
        }


        public static string FormatFileName(string fileName)
        {
            string invalidChars = System.Text.RegularExpressions.Regex.Escape(new string(System.IO.Path.GetInvalidFileNameChars()));
            string invalidRegStr = string.Format(@"([{0}]*\.+$)|([{0}]+)", invalidChars);

            return System.Text.RegularExpressions.Regex.Replace(fileName, invalidRegStr, "_");
        }
    }
}
