using System;
using System.Collections.Generic;
using System.Text;

namespace PersonalCalendar.Models
{
    public class TarotCard
    {
        public string Name { get; set; } = "";
        public string Meaning { get; set; } = "";
        public string ImagePath { get; set; } = ""; // относительный путь к картинке
    }
}
