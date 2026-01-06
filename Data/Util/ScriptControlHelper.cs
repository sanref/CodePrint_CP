using System;
using System.Text;
using MSScriptControl;
using Volartec.Framework.Globalization;

namespace Volartec.Framework.Common.Util
{
    public class ScriptControlHelper
    {
        public static object Eval(string expression)
        {
            string newExpression = string.Empty;
            StringBuilder message = null;
            

            if (!expression.StartsWith("{"))
            {
                return expression;
            }
            else
            {
                if (!expression.EndsWith("}"))
                {
                    //message.Append("The entered expression is not valid.\n\n");
                    //message.Append("Any expression must begin with an opening key ('{') and ");
                    //message.Append("finish with a closing key ('}').");
                    throw new Exception(ResourceHelper.Exceptions["ScriptControlHelper_Eval_01"]);
                }

                ScriptControl sc = new ScriptControl();
                sc.Language = "VBScript";

                //remove both extremes '{' and '}' 
                newExpression = expression.Substring(1, expression.Length - 2);

                try
                {
                    return sc.Eval(newExpression);
                }
                catch (Exception ex)
                {
                    //It is not possible to evaluate the entered expression
                    //Please, check that the expression is correctly specified and try again.
                    //Description:{0}
                    message = new StringBuilder();
                    message.AppendFormat(ResourceHelper.Exceptions["ScriptControlHelper_Eval_02"], ex.Message);
                    throw new Exception(message.ToString(), ex);
                }
            }
        }
    }
}
