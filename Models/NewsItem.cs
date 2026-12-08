using System;
using System.Collections.Generic;
using System.Text;

namespace PersonalCalendar.Models
{
    public class NewsItem
    {
        public string Title { get; set; } = "";
        public string Source { get; set; } = "";
        public string Url { get; set; } = "";
        public string Reason { get; set; } = ""; // почему показана
        public string Topic { get; set; } = "";  // тема для обратной связи
    }
}
