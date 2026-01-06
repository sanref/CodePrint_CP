using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Globalization;

namespace HelperData.Util
{
    public class ArgumentsString : Dictionary<string, string>
    {
        string _arguments;
        public ArgumentsString(string arguments)
        {
            _arguments = arguments;

            string[] args = arguments.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i <= args.GetUpperBound(0); i++)
            {
                string argKey = args[i].Split('=')[0];
                string argValue = args[i].Substring(args[i].IndexOf('=') + 1);
                this.Add(argKey.Trim(), argValue);
            }
        }
        public int? ToNullableInt32(string key)
        {
            if (string.IsNullOrEmpty(this[key]))
                return null;
            else
                return Convert.ToInt32(this[key]);
        }
        public Single? ToNullableSingle(string key)
        {
            if (string.IsNullOrEmpty(this[key]))
                return null;
            else
                return Convert.ToSingle(this[key]);
        }

        public int ToInt32(string key)
        {
            return Convert.ToInt32(this[key]);
        }

        public Single ToSingle(string key)
        {
            return Convert.ToSingle(this[key]);
        }

        public bool ToBoolean(string key)
        {
            return Convert.ToBoolean(this[key]);
        }

        public DateTime ToDateTime(string key)
        {
            return Convert.ToDateTime(this[key].Replace("'", ""));
        }

        public string ToString(string key)
        {
            if (string.IsNullOrEmpty(this[key]))
                return null;
            else
                return Convert.ToString(this[key]);
        }
    }

    public class StringHelper
    {
        static char[] hexDigits = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F' };

        public static int GetArgumentValueToInt32(string argumentName, string arguments)
        {
            string value = GetArgumentValue(argumentName, arguments);

            if (value != "")
                return Convert.ToInt32(value);

            return 0;
        }

        public static long GetArgumentValueToInt64(string argumentName, string arguments)
        {
            string value = GetArgumentValue(argumentName, arguments);

            if (value != "")
                return Convert.ToInt64(value);

            return 0;
        }

        public static bool GetArgumentValueToBool(string argumentName, string arguments)
        {
            string value = GetArgumentValue(argumentName, arguments);

            if (value != "")
            {
                if (value == "0")
                    return false;
                else if (value == "1")
                    return true;
                else
                    return Convert.ToBoolean(value);
            }

            return false;
        }

        public static DateTime GetArgumentValueToDateTime(string argumentName, string arguments)
        {
            return Convert.ToDateTime(GetArgumentValue(argumentName, arguments));
        }

        public static string GetArgumentValue(int position, string arguments)
        {
            string[] args = arguments.Split(';');
            if (args.Length > 0)
                return args[position];
            else
                return "";
        }
        public static string GetArgumentValue(string argumentName, string arguments)
        {
            string[] args = arguments.Split(';');
            for (int i = 0; i <= args.GetUpperBound(0); i++)
            {
                string[] arg = args[i].Split('=');
                if (arg[0].Trim() == argumentName)
                {
                    return arg[1].Trim();
                }
            }

            return "";
        }

        //Gets the Value between () for a in arguments.
        //Example: A in (1,2); B = 3 -> 1,2
        public static string GetInValue(string argumentName, string arguments)
        {
            string[] args = arguments.Split(';');
            for (int i = 0; i <= args.GetUpperBound(0); i++)
            {
                string[] arg = new string[2];
                if (args[i].ToUpper().Contains(" IN"))
                {
                    arg = args[i].ToUpper().Split(new string[] { " IN" }, StringSplitOptions.RemoveEmptyEntries);

                    if (arg[0].Trim() == argumentName.ToUpper())
                        return arg[1].Trim();
                }
            }
            return string.Empty;
        }

        //Ej1: argumentName ---> "A"
        //    arguments    ---> "A = 1; B In (3,4)"
        //    return       ---> "A = 1"

        //Ej2: argumentName ---> "B"
        //    arguments    ---> "A = 1; B In (3,4)"
        //    return       ---> "B In (3,4)"
        public static string GetArgument(string argumentName, string arguments)
        {
            string[] args = arguments.Split(';');
            string[] stringSeparator = new string[] { " In", " IN", " iN", " in", "=" };
            for (int i = 0; i <= args.GetUpperBound(0); i++)
            {
                string[] arg = args[i].Split(stringSeparator, StringSplitOptions.None);
                if (arg[0].Trim() == argumentName || arg[0].Trim() == "not " + argumentName)
                {
                    return args[i].Trim();
                }
            }

            return "";
        }

        public static T[] GetArray<T>(string arguments, string separator)
        {
            string[] args = arguments.Split(new char[] { separator[0] }, StringSplitOptions.RemoveEmptyEntries);
            T[] result = new T[args.Length];
            for (int i = 0; i <= args.GetUpperBound(0); i++)
                result[i] = (T)Convert.ChangeType(args[i].Trim(), typeof(T));
            return result;
        }

        public static string GetStringIntFromStringBool(string boolean)
        {
            switch (boolean.ToLower())
            {
                case "false":
                    return "0";
                case "true":
                    return "1";
                default:
                    return boolean;
            }
        }

        public static string NullOrEmpyToString(string arg1, string arg2)
        {
            if (string.IsNullOrEmpty(arg1))
                return arg2;
            else
                return arg1;
        }

        public static string StringDateToStringFormat(string date, string format)
        {
            DateTime myDate = DateTime.Now;
            if (DateTime.TryParse(date, out myDate))
            {
                myDate = Convert.ToDateTime(date);
                return myDate.ToString(format);
            }
            else
            {
                //si no pudo parsear en la cultura actual, intenta con cultura en español                
                CultureInfo ci = new CultureInfo("es-es");
                if (DateTime.TryParse(date, ci, DateTimeStyles.None, out myDate))
                    return myDate.ToString(format);
                else
                    return date;
            }
        }

        public static string CleanString(string stringToClean)
        {
            return stringToClean.Replace("\n", "").Replace("\r", "").Replace(",", "").Replace(";", "");
        }

        public static string CleanStringControlChars(string stringToClean)
        {
            string auxString = stringToClean.Replace("\n", " ").Replace("\r", " ").Replace("\t", " ");
            while (auxString.Contains("  "))
                auxString = auxString.Replace("  ", " ");
            return auxString;
        }

        /// <summary>
        /// Convert a .NET Color to a hex string.
        /// </summary>
        /// <returns>ex: "#FFFFFF", "#AB12E9"</returns>
        public static string ColorToHexString(Color color)
        {
            byte[] bytes = new byte[3];
            bytes[0] = color.R;
            bytes[1] = color.G;
            bytes[2] = color.B;
            char[] chars = new char[bytes.Length * 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                int b = bytes[i];
                chars[i * 2] = hexDigits[b >> 4];
                chars[i * 2 + 1] = hexDigits[b & 0xF];
            }
            return "#" + (new string(chars));
        }

        /// <summary>
        /// Remueve del final de string la cantidad de caracteres especificados
        /// Si la cadena de Null or Empty retorna Null or Empty
        /// Si la cantidad de caracteres a remover es superior al largo de la cadena retorna la cadena original
        /// </summary>
        /// <param name="stringToRemove"></param>
        /// <param name="characters"></param>
        /// <returns></returns>
        public static string Remove(string stringToRemove, int characters)
        {
            if (!string.IsNullOrEmpty(stringToRemove))
            {
                if ((stringToRemove.Length - characters) < 0)
                {
                    return stringToRemove;
                }
                else
                {
                    return stringToRemove.Substring(0, stringToRemove.Length - characters);
                }
            }
            else
            {
                return stringToRemove;
            }
        }

        /// <summary>
        /// Remueve del final de string la cantidad de caracteres especificados
        /// Si la cadena de Null or Empty retorna Null or Empty
        /// Si la cantidad de caracteres a remover es superior al largo de la cadena retorna la cadena original
        /// </summary>
        /// <param name="stringToRemove"></param>
        /// <param name="characters"></param>
        /// <returns></returns>
        public static StringBuilder Remove(StringBuilder stringToRemove, int characters)
        {
            if (stringToRemove.Length > 0)
            {
                if ((stringToRemove.Length - characters) < 0)
                {
                    return stringToRemove;
                }
                else
                {
                    return stringToRemove.Remove(stringToRemove.Length - characters, characters);
                }
            }
            else
            {
                return stringToRemove;
            }
        }

        /// <summary>
        /// Devuelve una expresion, en la cual todos los valores encerrados 
        /// entre un delimitador de apertura y un delimitador de cierre han
        /// sido reemplazados por un caracter de reemplazo.
        /// </summary>
        /// <param name="expression">La expresion</param>
        /// <param name="openDelimiter">El delimitador de apertura</param>
        /// <param name="closeDelimiter">El delimitador de cierre</param>
        /// <param name="replaceChar">El caracter de reemplazo</param>
        /// <returns></returns>
        public static string ReplaceString(string expression, char openDelimiter, char closeDelimiter, char replaceChar)
        {
            StringBuilder result = new StringBuilder();
            long counter = 0;
            bool delimiterFlag = openDelimiter == closeDelimiter;

            for (int i = 0; i < expression.Length; i++)
            {
                if (expression[i] == openDelimiter)
                {
                    if (openDelimiter != closeDelimiter || (openDelimiter == closeDelimiter && counter == 0))
                        counter++;
                }

                if (counter > 0)
                    result.Append(replaceChar);
                else
                    result.Append(expression[i]);

                if (!delimiterFlag)
                {
                    if (expression[i] == closeDelimiter)
                    {
                        counter--;
                        delimiterFlag = openDelimiter == closeDelimiter;
                    }
                }
                else if (counter > 0)
                    delimiterFlag = false;
            }

            return result.ToString();
        }

        public static string Concatenate(string[] items, string separator)
        {
            return string.Join(separator, items);
        }

        public static string Concatenate(List<int> items, string separator)
        {
            string concat = string.Empty;
            foreach (int item in items)
                concat += item.ToString() + separator;
            return Remove(concat, 1);
        }

        public static string Concatenate(int[] items, string separator)
        {
            string concat = string.Empty;
            foreach (int item in items)
                concat += item.ToString() + separator;
            return Remove(concat, 1);
        }

        public static string Concatenate(List<int?> items, string separator)
        {
            string concat = string.Empty;
            foreach (int? item in items)
                if (item != null)
                    concat += item.ToString() + separator;
            return Remove(concat, 1);
        }

        public static string Concatenate(List<string> items, string separator)
        {
            if (items != null && items.Count > 0)
                return Concatenate(items.ToArray(), separator);
            else
                return "";
        }

        public static string Concatenate<T>(List<T> objs, string propertyName, string separator)
        {
            string concat = string.Empty;
            //if (!string.IsNullOrEmpty(propertyName))
            //{
            //    foreach (T obj in objs)
            //        if (obj != null)
            //            concat += ReflectionHelper.GetProperty(obj, propertyName).ToString() + separator;
            //}
            return Remove(concat, 1);
        }

        /// <summary>
        /// Devuelve una expresion, en cual cada uno de sus valores
        /// encontrados de oldString han sido reemplazados por un string de remplazo
        /// de acuerdo al delimitador establecido.
        /// </summary>
        /// <param name="expression">La expresion</param>
        /// <param name="openDelimiter">El delimitador</param>
        /// <param name="closeDelimiter">La cadena a remmplazar</param>
        /// <param name="replaceChar">La cadena de reemplazo</param>
        /// <returns></returns>
        public static string ReplaceString(string expression, char delimiter, string oldString, string replaceString)
        {
            string[] expressionValues = expression.Split(new char[] { delimiter }, StringSplitOptions.RemoveEmptyEntries);

            string result = "";

            foreach (string s in expressionValues)
            {
                if (s != oldString)
                    result += s + delimiter;
                else if (!string.IsNullOrEmpty(replaceString))
                    result += replaceString + delimiter;
            }

            return result;
        }

        public static bool HasRepeatElement(string expression, char separator)
        {
            if (!string.IsNullOrEmpty(expression))
            {
                string[] expressions = expression.Split(new char[] { separator }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < expressions.Length; i++)
                {
                    for (int j = 0; j < expressions.Length; j++)
                    {
                        if (i != j && expressions[i] == expressions[j])
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public static bool ContainsString(string expression, char delimiter, string stringSearch)
        {
            string[] expressionValues = expression.Split(new char[] { delimiter }, StringSplitOptions.RemoveEmptyEntries);

            string auxSearchString = stringSearch;
            if (!string.IsNullOrEmpty(auxSearchString))
                auxSearchString = auxSearchString.Trim();

            foreach (string s in expressionValues)
            {
                string auxString = s;
                if (!string.IsNullOrEmpty(auxString))
                    auxString = auxString.Trim();

                if (string.Equals(auxString, auxSearchString, StringComparison.InvariantCultureIgnoreCase))
                    return true;
            }

            return false;
        }

        public static string RemoveDuplicateElements(string expression, string separator)
        {
            string[] expList = expression.Split(separator.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            List<string> result = new List<string>();

            foreach (string item in expList)
            {
                if (!result.Exists(a => a == item))
                    result.Add(item);
            }
            return Concatenate(result, separator);
        }

        public static string ParseNull(object value, string format)
        {
            string result = string.Empty;

            if (value != null)
            {
                if (!string.IsNullOrEmpty(format))
                    result = string.Format(format, value);
                else
                    result = Convert.ToString(value);
            }

            return result;
        }

        public static string ArrayToSQLInValues(string[] items)
        {
            string result = string.Empty;

            for (int i = items.GetLowerBound(0); i <= items.GetUpperBound(0); i++)
            {
                if (!string.IsNullOrEmpty(result))
                    result = result + ",";

                result = result + "'" + items[i] + "'";
            }

            return result;
        }

        public static string[,] ArgsToMatrix(string arguments, string rowSeparator, string columnSeparator, int columnCount)
        {
            string[,] matrix = null;

            if (!string.IsNullOrEmpty(arguments))
            {
                string[] rows = arguments.Split(new char[] { rowSeparator[0] });

                matrix = new string[columnCount, rows.Length];

                for (int i = rows.GetLowerBound(0); i <= rows.GetUpperBound(0); i++)
                {
                    string[] aux = rows[i].Split(new char[] { columnSeparator[0] });

                    for (int j = 0; j < columnCount; j++)
                        matrix[j, i] = aux[j];
                }
            }
            else
                matrix = new string[columnCount, 1];

            return matrix;
        }

        public static string Left(string str, int lenght)
        {
            if (!string.IsNullOrEmpty(str) && str.Length > lenght)
                return str.Substring(0, lenght);
            return str;
        }

        public static string Right(string str, int lenght)
        {
            if (!string.IsNullOrEmpty(str) && str.Length > lenght)
                return str.Substring(str.Length - lenght, lenght);
            return str;
        }
    }
}
