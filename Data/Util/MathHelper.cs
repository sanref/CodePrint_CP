using System;

namespace Volartec.Framework.Common.Util
{
    public class MathHelper
    {
        private const int ROUND_DECIMAL = 2;

        public static float? Round(float? number)
        {
            return (float?)Math.Round(Convert.ToDecimal(number), ROUND_DECIMAL);
        }

        public static float? Round(float? number, int decimals)
        {
            return (float?)Math.Round(Convert.ToDecimal(number), decimals);
        }

        public static decimal? Round(decimal? number)
        {
            return (decimal?)Math.Round(number.Value, ROUND_DECIMAL);
        }

        public static decimal? Round(decimal? number, int decimals)
        {
            return (decimal?)Math.Round(number.Value, decimals);
        }

        public static double? Round(double? number)
        {
            return (double?)Math.Round(number.Value, ROUND_DECIMAL);
        }

        public static double? Round(double? number, int decimals)
        {
            return (double?)Math.Round(number.Value, decimals);
        }
    }
}
