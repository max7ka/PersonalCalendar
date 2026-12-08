using System;
using System.Collections.Generic;
using System.Text;

namespace PersonalCalendar.Models
{
    public class AppData
    {
        public UserProfile Profile { get; set; } = new();
        public List<Habit> Habits { get; set; } = new();
        public Dictionary<string, int> TopicScores { get; set; } = new(); // тема -> вес
    }
}
