using System;
using System.Globalization;

namespace IranianShop.Service.Extentions
{
    public static class PersianDate
    {
        public static string ToShamsi(this DateTime date)
        {
            PersianCalendar persianCalendar = new PersianCalendar();

            return persianCalendar.GetDayOfMonth(date).ToString("00") + " / " + persianCalendar.GetMonth(date).ToString("00") + " / " + persianCalendar.GetYear(date).ToString();
        }
    }
}
