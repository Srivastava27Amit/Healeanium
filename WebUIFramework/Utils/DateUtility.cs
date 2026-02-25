using System;
using System.Globalization;

namespace WebUIFramework.Utils
{
    /// <summary>
    /// Date Utility
    /// </summary>
    public static class DateUtility
    {
        private static readonly string[] dateTimeFormats = { "dd/MM/yyyy", "d/MM/yyyy", "dd/M/yyyy", "d/M/yyyy", "ddMMyyyy", "M/d/yyyy h:mm:ss tt" };

        /// <summary>
        /// Date Format enum
        /// </summary>
        public enum DateFormat
        {
            DDMMYYYY,

            /// <summary>
            /// returns date in dd MMMM yyyy format. Ex- 02 July 2022 or 03 September 2022
            /// </summary>
            dd_MMMM_yyyy,

            yyyy_MM_dd,
            yyyy_MM_dd_HH_mm_ss,
            yyyy_MM_dd_HH_mm
        }

        /// <summary>
        /// To Date Format
        /// </summary>
        /// <param name="date"></param>
        /// <param name="dateFormat"></param>
        /// <returns></returns>
        public static string ToDateFormat(this DateTime date, DateFormat dateFormat)
        {
            var format = string.Empty;

            switch (dateFormat)
            {
                case DateFormat.DDMMYYYY:
                    format = "dd/MM/yyyy";
                    break;

                case DateFormat.dd_MMMM_yyyy:
                    format = "dd MMMM yyyy";
                    break;

                case DateFormat.yyyy_MM_dd_HH_mm:
                    format = "yyyy-MM-dd HH:mm:00.000";
                    break;

                case DateFormat.yyyy_MM_dd_HH_mm_ss:
                    format = "yyyy-MM-dd HH:mm:ss.000";
                    break;

                case DateFormat.yyyy_MM_dd:
                    format = "yyyy-MM-dd";
                    break;
            }

            return date.ToString(format);
        }

        public static DateTime ConvertToDate(string date)
            => DateTime.ParseExact(date, dateTimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None);

        /// <summary>
        /// To Date Format ddMMMYYYY
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string ToDateFormatddMMYYYY(this DateTime date) => date.ToString("ddMMyyyy");

        /// <summary>
        /// To Date Format ddMMM
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string ToDateFormatddMMM(this DateTime date)
        {
            return date.ToString("ddMMM");
        }

        /// <summary>
        /// To Date Format ddMMMYY
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string ToDateFormatddMMMYY(this DateTime date)
        {
            return date.ToString("ddMMMyy");
        }

        public static string ToDateFormatddyyMMM(this DateTime date)
        {
            return date.ToString("yyMMM");
        }

        public static DateTime GetMaxDateTime(string year, string month)
        {
            return new DateTime(Int32.Parse(year), Int32.Parse(month), DateTime.DaysInMonth(Int32.Parse(year), Int32.Parse(month)));
        }

        public static DateTime GetNextWeekday(DateTime start, DayOfWeek day)
        {
            int daysToAdd = ((int)day - (int)start.DayOfWeek + 7) % 7;
            return start.AddDays(daysToAdd);
        }

        public static string GetLastMonthAndCurrentYear() => DateTime.Now.AddMonths(-1).ToString("MMM") + DateTime.Now.ToString("yy");
    }
}