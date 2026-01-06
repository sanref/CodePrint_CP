using System;
using System.Collections.Generic;
using Volartec.Framework.Common.Reflection;
using Volartec.Framework.Common.Enums;
using System.Globalization;
using Volartec.Framework.Globalization;

namespace Volartec.Framework.Common.Util
{
    public enum BaseDateType
    {
        VB6,
        SQLServer,
        NetFramework
    }

    public class DateTimeHelper
    {
        /// <summary>
        /// Retorna el minimo DateTime permitido de acuerdo al Tipo de Fecha Base. 
        /// </summary>
        /// <param name="baseDateType">Tipo de Fecha Base.</param>
        /// <returns></returns>
        public static DateTime GetBaseDate(BaseDateType baseDateType)
        {
            DateTime baseDate = DateTime.MinValue;

            switch (baseDateType)
            {
                case BaseDateType.VB6:
                    baseDate = new DateTime(1899, 12, 30);
                    break;
                case BaseDateType.SQLServer:
                    baseDate = GetMinDate();
                    break;
                default:
                    baseDate = DateTime.MinValue;
                    break;
            }

            return baseDate;
        }
        /// <summary>
        /// Retorna el valor en punto flotante que representa el total de dias entre la primera fecha 
        /// y la fecha minima permitida en .NET.
        /// </summary>
        /// <param name="date">Una Fecha.</param>        
        /// <returns></returns>
        public static double GetTotalDays(DateTime date)
        {
            return GetTotalDays(date, BaseDateType.NetFramework);
        }
        /// <summary>
        /// Retorna el valor en punto flotante que representa el total de dias entre la primera fecha 
        /// y la fecha minima del Tipo de Fecha Base.
        /// </summary>
        /// <param name="date">Una Fecha.</param>
        /// <param name="baseDateType">Tipo de Fecha Base.</param>
        /// <returns></returns>
        public static double GetTotalDays(DateTime date, BaseDateType baseDateType)
        {
            if(baseDateType==BaseDateType.VB6)
                return TimeSpan.FromTicks(date.Ticks).TotalDays - TimeSpan.FromTicks(GetBaseDate(baseDateType).Ticks).TotalDays;
            else
                return (new TimeSpan(date.Ticks)).TotalDays;
        }
        /// <summary>
        /// Retorna el valor en punto flotante que representa el total de horas entre la primera fecha 
        /// y la fecha minima permitida en .NET.
        /// </summary>
        /// <param name="date">Una Fecha.</param>        
        /// <returns></returns>
        public static double GetTotalHours(DateTime date)
        {
            return GetTotalHours(date, BaseDateType.NetFramework);
        }
        /// <summary>
        /// Retorna el valor en punto flotante que representa el total de horas entre la primera fecha 
        /// y la fecha minima del Tipo de Fecha Base.
        /// </summary>
        /// <param name="date">Una Fecha.</param>
        /// <param name="baseDateType">Tipo de Fecha Base.</param>
        /// <returns></returns>
        public static double GetTotalHours(DateTime date, BaseDateType baseDateType)
        {
            if(baseDateType==BaseDateType.VB6)
                return TimeSpan.FromTicks(date.Ticks).TotalHours - TimeSpan.FromTicks(GetBaseDate(baseDateType).Ticks).TotalHours;
            else
                return (new TimeSpan(date.Ticks)).TotalHours;
            
        }
        /// <summary>
        /// Retorna el valor en punto flotante que representa el total de minutos entre la primera fecha 
        /// y la fecha minima permitida en .NET.
        /// </summary>
        /// <param name="date">Una Fecha.</param>        
        /// <returns></returns>
        public static double GetTotalMinutes(DateTime date)
        {
            return GetTotalMinutes(date, BaseDateType.NetFramework);
        }
        /// <summary>
        /// Retorna el valor en punto flotante que representa el total de minutos entre la primera fecha 
        /// y la fecha minima del Tipo de Fecha Base.
        /// </summary>
        /// <param name="date">Una Fecha.</param>
        /// <param name="baseDateType">Tipo de Fecha Base.</param>
        /// <returns></returns>
        public static double GetTotalMinutes(DateTime date, BaseDateType baseDateType)
        {
            if (baseDateType == BaseDateType.VB6)
                return TimeSpan.FromTicks(date.Ticks).TotalMinutes - TimeSpan.FromTicks(GetBaseDate(baseDateType).Ticks).TotalMinutes;
            else
                return (new TimeSpan(date.Ticks)).TotalMinutes;
        }
        /// <summary>
        /// Retorna el valor en punto flotante que representa el total de segundos entre la primera fecha 
        /// y la fecha minima permitida en .NET.
        /// </summary>
        /// <param name="date">Una Fecha.</param>        
        /// <returns></returns>
        public static double GetTotalSeconds(DateTime date)
        {
            return GetTotalSeconds(date, BaseDateType.NetFramework);
        }
        /// <summary>
        /// Retorna el valor en punto flotante que representa el total de segundos entre la primera fecha 
        /// y la fecha minima del Tipo de Fecha Base.
        /// </summary>
        /// <param name="date">Una Fecha.</param>
        /// <param name="baseDateType">Tipo de Fecha Base.</param>
        /// <returns></returns>
        public static double GetTotalSeconds(DateTime date, BaseDateType baseDateType)
        {
            if (baseDateType == BaseDateType.VB6)
                return TimeSpan.FromTicks(date.Ticks).TotalSeconds - TimeSpan.FromTicks(GetBaseDate(baseDateType).Ticks).TotalSeconds;
            else
                return (new TimeSpan(date.Ticks)).TotalSeconds;
        }
        /// <summary>
        /// Retorna el valor en punto flotante que representa el total de segundos entre la primera fecha 
        /// y la segunda.
        /// </summary>
        /// <param name="date1">La primera Fecha.</param>
        /// <param name="date2">La Segunda Fecha.</param>        
        /// <returns></returns>
        public static double GetTotalSeconds(DateTime date1, DateTime date2)
        {
            return GetTotalSeconds(date1, date2, false);
        }
        /// <summary>
        /// Retorna el valor en punto flotante que representa el total de segundos entre la primera fecha 
        /// y la segunda.
        /// </summary>
        /// <param name="date1">La primera Fecha.</param>
        /// <param name="date2">La Segunda Fecha.</param>
        /// <param name="absoluteDifference">Indica se de retorna el total en valor absoluto.</param>
        /// <returns></returns>
        public static double GetTotalSeconds(DateTime date1, DateTime date2, bool absoluteDifference)
        {
            if (absoluteDifference)
                return Math.Abs(date1.Subtract(date2).TotalSeconds);
            else
                return date1.Subtract(date2).TotalSeconds;

        }
        /// <summary>
        /// Determinar si la cadena enviada correpode a una Fecha.
        /// </summary>
        /// <param name="date">Una Fecha</param>
        /// <param name="dateFormat">Formato de fecha</param>
        /// <returns></returns>
        public static bool IsDate(string date)
        {
            return ReflectionHelper.IsDate(date);
        }
        /// <summary>
        /// Determinar si la cadena enviada correpode a una Fecha.
        /// </summary>
        /// <param name="date">Una Fecha</param>
        /// <param name="dateFormat">Formato de fecha</param>
        /// <returns></returns>
        public static bool IsDate(string date, string dateFormat)
        {
            return ReflectionHelper.IsDate(date, dateFormat);
        }
        /// <summary>
        /// Devuelve el menor valor posible establecido para DateTime = 1900/01/01.
        /// </summary>
        /// <returns></returns>
        public static DateTime GetMinDate()
        {
            return new DateTime(1900, 1, 1);
        }

        /// <summary>
        /// Devuelve 1/1/1960
        /// </summary>
        /// <returns></returns>
        public static DateTime GetAppMinDate()
        {
            return new DateTime(1960, 1, 1);
        }

        /// <summary>
        /// Devuelve el mayor valor posible establecido para DateTime = 2180/01/01.
        /// </summary>
        /// <returns></returns>
        public static DateTime GetMaxDate()
        {
            return new DateTime(2180, 01, 01);
        }
        /// <summary>
        /// Determina si un DateTime especificado es mayor que otro DateTime especificado. 
        /// </summary>
        /// <param name="dateTime1">La primera Fecha.</param>
        /// <param name="dateTime2">La segunda Fecha.</param>
        /// <returns></returns>
        public static bool IsEarlierThan(DateTime? dateTime1, DateTime? dateTime2)
        {
            return IsEarlierThan(dateTime1, dateTime2, false);
        }
        /// <summary>
        /// Determina si un DateTime especificado es mayor que otro DateTime especificado. 
        /// </summary>
        /// <param name="dateTime1">La primera Fecha.</param>
        /// <param name="dateTime2">La segunda Fecha.</param>
        /// <param name="includeEqual">Indica si se debe considerar valores iguales o no.</param>
        /// <returns></returns>
        public static bool IsEarlierThan(DateTime? dateTime1, DateTime? dateTime2, bool includeEqual)
        {
            if (!dateTime1.HasValue)
                dateTime1 = GetMinDate();

            if (!dateTime2.HasValue)
                dateTime2 = GetMaxDate();

            return IsEarlierThan(dateTime1.Value, dateTime2.Value, includeEqual);

        }
        /// <summary>
        /// Determina si un DateTime especificado es mayor que otro DateTime especificado. 
        /// </summary>
        /// <param name="dateTime1">La primera Fecha.</param>
        /// <param name="dateTime2">La segunda Fecha.</param>
        /// <returns></returns>
        public static bool IsEarlierThan(DateTime dateTime1, DateTime dateTime2)
        {
            return IsEarlierThan(dateTime1, dateTime2, false);
        }
        /// <summary>
        /// Determina si un DateTime especificado es mayor que otro DateTime especificado. 
        /// </summary>
        /// <param name="dateTime1">La primera Fecha.</param>
        /// <param name="dateTime2">La segunda Fecha.</param>
        /// <param name="includeEqual">Indica si se debe considerar valaores iguales o no.</param>
        /// <returns></returns>
        public static bool IsEarlierThan(DateTime dateTime1, DateTime dateTime2, bool includeEqual)
        {
            return includeEqual ? dateTime1.CompareTo(dateTime2) <= 0 : dateTime1.CompareTo(dateTime2) < 0;
        }
        /// <summary>
        /// Determina si un DateTime especificado es igual que otro DateTime especificado. 
        /// </summary>
        /// <param name="dateTime1">La primera Fecha.</param>
        /// <param name="dateTime2">La segunda Fecha.</param>
        /// <returns></returns>
        public static bool IsSameAs(DateTime? dateTime1, DateTime? dateTime2)
        {
            if (!dateTime1.HasValue)
                dateTime1 = GetMinDate();

            if (!dateTime2.HasValue)
                dateTime2 = GetMaxDate();

            return IsSameAs(dateTime1.Value, dateTime2.Value);
        }
        /// <summary>
        /// Determina si un DateTime especificado es igual que otro DateTime especificado. 
        /// </summary>
        /// <param name="dateTime1">La primera Fecha.</param>
        /// <param name="dateTime2">La segunda Fecha.</param>
        /// <returns></returns>
        public static bool IsSameAs(DateTime dateTime1, DateTime dateTime2)
        {
            return dateTime1.CompareTo(dateTime2) == 0;
        }
        /// <summary>
        /// Determina si un DateTime especificado es menor que otro DateTime especificado. 
        /// </summary>
        /// <param name="dateTime1">La primera Fecha.</param>
        /// <param name="dateTime2">La segunda Fecha.</param>
        /// <returns></returns>
        public static bool IsLaterThan(DateTime? dateTime1, DateTime? dateTime2)
        {
            return IsLaterThan(dateTime1, dateTime2, false);
        }
        /// <summary>
        /// Determina si un DateTime especificado es menor que otro DateTime especificado. 
        /// </summary>
        /// <param name="dateTime1">La primera Fecha.</param>
        /// <param name="dateTime2">La segunda Fecha.</param>
        /// <param name="includeEqual">Indica si se debe considerar valaores iguales o no.</param>
        /// <returns></returns>
        public static bool IsLaterThan(DateTime? dateTime1, DateTime? dateTime2, bool includeEqual)
        {
            if (!dateTime1.HasValue)
                dateTime1 = GetMinDate();

            if (!dateTime2.HasValue)
                dateTime2 = GetMaxDate();

            return IsLaterThan(dateTime1.Value, dateTime2.Value, includeEqual);
        }
        /// <summary>
        /// Determina si un DateTime especificado es menor que otro DateTime especificado. 
        /// </summary>
        /// <param name="dateTime1">La primera Fecha.</param>
        /// <param name="dateTime2">La segunda Fecha.</param>
        /// <returns></returns>
        public static bool IsLaterThan(DateTime dateTime1, DateTime dateTime2)
        {
            return IsLaterThan(dateTime1, dateTime2, false);
        }
        /// <summary>
        /// Determina si un DateTime especificado es menor que otro DateTime especificado. 
        /// </summary>
        /// <param name="dateTime1">La primera Fecha.</param>
        /// <param name="dateTime2">La segunda Fecha.</param>
        /// <param name="includeEqual">Indica si se debe considerar valaores iguales o no.</param>
        /// <returns></returns>
        public static bool IsLaterThan(DateTime dateTime1, DateTime dateTime2, bool includeEqual)
        {
            return includeEqual ? dateTime1.CompareTo(dateTime2) >= 0 : dateTime1.CompareTo(dateTime2) > 0;
        }
        /// <summary>
        /// Devuelve el mayor valor posible aceptado por el motor SQL Server, DateTime = 9999/12/31 23:59:59.
        /// </summary>
        /// <returns></returns>
        public static DateTime GetSQLMaxDate()
        {
            return new DateTime(9999, 12, 31, 23, 59, 59);
        }
        /// <summary>
        /// Devuelve el menor valor posible aceptado por el motor SQL Server, DateTime = 1753/01/01 12:00:00.
        /// </summary>
        /// <returns></returns>
        public static DateTime GetSQLMinDate()
        {
            return new DateTime(1753, 1, 1, 12, 0, 0);
        }

        public static double GetDiffDays(DateTime? dateTime1, DateTime? dateTime2)
        {
            return GetDiffDays(dateTime1.Value, dateTime2.Value);
        }
        public static double GetDiffDays(DateTime dateTime1, DateTime dateTime2)
        {
            double days1 = GetTotalDays(dateTime1);
            double days2 = GetTotalDays(dateTime2);
            return days2 - days1;
        }

        public static double GetDiffHours(DateTime dateTime1, DateTime dateTime2)
        {
            double days1 = GetTotalHours(dateTime1);
            double days2 = GetTotalHours(dateTime2);
            return days2 - days1;
        }

        public static double GetDiffMinutes(DateTime? dateTime1, DateTime? dateTime2)
        {
            return GetDiffMinutes(dateTime1.Value, dateTime2.Value);
        }

        public static double GetDiffMinutes(DateTime dateTime1, DateTime dateTime2)
        {
            double days1 = GetTotalMinutes(dateTime1);
            double days2 = GetTotalMinutes(dateTime2);
            return days2 - days1;
        }

        public static DateTime DateSerial()
        {
            return new DateTime(1900, 1, 1);
        }

        public static DateTime DateSerial(int year, int month, int day)
        {
            return new DateTime(year, month, day);
        }

        public static DateTime DateSerial(DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day);
        }

        public static DateTime DateSerial(DateTime? date)
        {
            return new DateTime(date.Value.Year, date.Value.Month, date.Value.Day);
        }

        public static DateTime TimeSerial()
        {
            return new DateTime(1900, 1, 1, 0, 0, 0);
        }

        public static DateTime TimeSerial(int hour, int minute, int second)
        {
            return new DateTime(1900, 1, 1, hour, minute, second);
        }

        public static DateTime TimeSerial(DateTime date)
        {
            return new DateTime(1900, 1, 1, date.Hour, date.Minute, date.Second);
        }
        public static DateTime TimeSerial(DateTime? date)
        {
            return new DateTime(1900, 1, 1, date.Value.Hour, date.Value.Minute, date.Value.Second);
        }
        /// <summary>
        /// Agrega al date1 las horas representadas por la fecha date2 de ese día
        /// </summary>
        /// <returns></returns>
        public static DateTime AddTimePart(DateTime? date1, DateTime? date2)
        {
            return date1.Value.AddHours(date2.Value.Subtract(date2.Value.Date).TotalHours);
        }
        /// <summary>
        /// Agrega al date1 las horas representadas por la fecha date2 de ese día
        /// </summary>
        /// <returns></returns>
        public static DateTime AddTimePart(DateTime date1, DateTime date2)
        {
            return date1.AddHours(date2.Subtract(date2.Date).TotalHours);
        }

        /// <summary>
        /// Remplaza el TimePart (horas) del date1 por el TimePart de la fecha date2 
        /// </summary>
        /// <returns></returns>
        public static DateTime ReplaceTimePart(DateTime? date1, DateTime? date2)
        {
            return date1.Value.Date.AddHours(date2.Value.Subtract(date2.Value.Date).TotalHours);
        }
        /// <summary>
        /// Remplaza el TimePart (horas) del date1 por el TimePart de la fecha date2 
        /// </summary>
        /// <returns></returns>
        public static DateTime ReplaceTimePart(DateTime date1, DateTime date2)
        {
            return date1.Date.AddHours(date2.Subtract(date2.Date).TotalHours);
        }

        public static DateTime Substract(DateTime date1, DateTime date2)
        {
            return new DateTime(date1.Ticks - date2.Ticks);
        }

        public static DateTime Substract(DateTime? date1, DateTime? date2)
        {
            return new DateTime(date1.Value.Ticks - date2.Value.Ticks);
        }

        public static bool IsMaxDate(DateTime? date)
        {
            return IsSameAs(date, GetMaxDate());
        }

        public static bool IsMinDate(DateTime? date)
        {
            return IsSameAs(date, GetMinDate());
        }

        public static bool IsAppMinDate(DateTime? date)
        {
            return IsSameAs(date, GetAppMinDate());
        }
        /// <summary>
        /// Devuelve una lista de Date que contiene todas las fechas apartir de la fecha initDate hasta 
        /// la ultima fecha de la escala.
        /// </summary>
        /// <param name="initDate"></param>
        /// <param name="scale"></param>
        /// <returns></returns>
        public static List<DateTime> GetDatesOfScale(DateTime initDate, TimeScales scale)
        {
            CultureInfo cultInfo = CultureInfo.CurrentCulture;
            List<DateTime> listDates = new List<DateTime>();
            DateTime nextDay = DateTime.MinValue;

            switch (scale)
            {
                case TimeScales.daily:
                    listDates.Add(initDate);
                    break;
                case TimeScales.weekly:

                    DateTime lastDateOfWeek = initDate.Date;
                    //sumo un dia asta llegar al primer dia de la semana siguiente
                    while (lastDateOfWeek.DayOfWeek != cultInfo.DateTimeFormat.FirstDayOfWeek)
                        lastDateOfWeek = lastDateOfWeek.AddDays(1);

                    if (lastDateOfWeek == initDate)
                        lastDateOfWeek = lastDateOfWeek.AddDays(6);// si estaba en el primer dia de la semana me faltan 6 dia para llegar al ultimo dia
                    else
                        lastDateOfWeek = lastDateOfWeek.AddDays(-1);//si no debo restar 1 ya que estoy para en el primer dia de la semana siguiente

                    for (int i = 0; i < 7; i++)
                    {
                        nextDay = initDate.AddDays(i);
                        listDates.Add(nextDay);
                        if (nextDay.ToShortDateString() == lastDateOfWeek.ToShortDateString())
                            break;
                    }
                    break;
                case TimeScales.monthly:

                    DateTime lastDateOfMonth = DateTime.MinValue;
                    int daysOfMonth = cultInfo.Calendar.GetDaysInMonth(initDate.Year, initDate.Month);//obtengo la cantidad de dias del mes
                    lastDateOfMonth = new DateTime(initDate.Year, initDate.Month, daysOfMonth);//obtengo el ultimo dia del mes del año

                    for (int i = 0; i < daysOfMonth; i++)
                    {
                        nextDay = initDate.AddDays(i);
                        listDates.Add(nextDay);
                        if (nextDay.ToShortDateString() == lastDateOfMonth.ToShortDateString())
                            break;
                    }
                    break;
                case TimeScales.quarterly:
                case TimeScales.halfyearly:
                case TimeScales.yearly:
                default:
                    throw new NotImplementedException("Scale not implemented in this function");
            }

            return listDates;
        }

        public static string GetMonthName(int month)
        {
            return ResourceHelper.Values["DateTimeHelper_GetMonthName_" + month.ToString()];
        }

        public static int GetWeekOfYear(DateTime date)
        {
            return CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(date, CalendarWeekRule.FirstDay, CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek);
        }

        public static DateTime GetFirstDayOfWeek(DateTime dt)
        {
            return GetFirstDayOfWeek(dt, CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek);
        }

        public static DateTime GetFirstDayOfWeek(DateTime dt, DayOfWeek startOfWeek)
        {
            int diff = dt.DayOfWeek - startOfWeek;
            if (diff < 0)
            {
                diff += 7;
            }
            return dt.AddDays(-1 * diff).Date;
        }

        public static List<int> GetWeekNumbers(DateTime date1, DateTime date2)
        {
            DateTime from = date1;
            DateTime to = date2;
            
            List<int> weekNumbers = new List<int>();
            DateTime auxDate = from;
            int toWeekOfYear = GetWeekOfYear(to);
            int weekOfYear = 0;
            int prevWeekOfYear = 0;
            
            do
            {
                prevWeekOfYear = weekOfYear;

                weekOfYear = GetWeekOfYear(auxDate);

                if (prevWeekOfYear == 53 && weekOfYear ==2)
                {
                    weekNumbers.Add(1); 
                }
                if (IsLaterThan(auxDate, to) && weekOfYear != toWeekOfYear)
                {
                    weekOfYear = toWeekOfYear;
                }
                else
                    weekNumbers.Add(weekOfYear);

                auxDate = auxDate.AddDays(7);

            } while (auxDate.AddDays(-7) < to && weekOfYear != toWeekOfYear);

            return weekNumbers;
        }

        public static DateTime GetLastDateOfMonth(DateTime date)
        {
            int month = date.Month;
            int year = date.Year;

            CultureInfo cultInfo = CultureInfo.CurrentCulture;
            DateTime lastDateOfMonth = DateTime.MinValue;
            int daysOfMonth = cultInfo.Calendar.GetDaysInMonth(year, month);//obtengo la cantidad de dias del mes
            lastDateOfMonth = new DateTime(year, month, daysOfMonth);//obtengo el ultimo dia del mes del año

            return lastDateOfMonth;
        }
    }
}
