using System;
using System.Collections.Generic;
using System.Text;

namespace PersonalCalendar.Services
{
    public static class ProfileService
    {
        public static int CalculateAge(DateTime birthDate)
        {
            var today = DateTime.Today;
            var age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;
            return age;
        }

        public static string GetZodiac(DateTime date)
        {
            int m = date.Month, d = date.Day;
            if ((m == 3 && d >= 21) || (m == 4 && d <= 19)) return "Овен";
            if ((m == 4 && d >= 20) || (m == 5 && d <= 20)) return "Телец";
            if ((m == 5 && d >= 21) || (m == 6 && d <= 20)) return "Близнецы";
            if ((m == 6 && d >= 21) || (m == 7 && d <= 22)) return "Рак";
            if ((m == 7 && d >= 23) || (m == 8 && d <= 22)) return "Лев";
            if ((m == 8 && d >= 23) || (m == 9 && d <= 22)) return "Дева";
            if ((m == 9 && d >= 23) || (m == 10 && d <= 22)) return "Весы";
            if ((m == 10 && d >= 23) || (m == 11 && d <= 21)) return "Скорпион";
            if ((m == 11 && d >= 22) || (m == 12 && d <= 21)) return "Стрелец";
            if ((m == 12 && d >= 22) || (m == 1 && d <= 19)) return "Козерог";
            if ((m == 1 && d >= 20) || (m == 2 && d <= 18)) return "Водолей";
            return "Рыбы";
        }
    }
}
