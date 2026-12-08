using PersonalCalendar.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace PersonalCalendar.Models
{
    public class UserProfile
    {
        public string Name { get; set; } = "";
        public DateTime BirthDate { get; set; } = new DateTime(2000, 1, 1);
        public List<string> Interests { get; set; } = new();
        public int Age => ProfileService.CalculateAge(BirthDate);
        public string Zodiac => ProfileService.GetZodiac(BirthDate);
    }
}
