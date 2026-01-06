using System;
using System.Net.Mail;

namespace Volartec.Framework.Common.Util
{
    public class MailHelper
    {
        public static bool MailValidate(string mailAccount)
        {
            try
            {
                MailAddress m = new MailAddress(mailAccount);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
