using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace Day04Todo
{
    public enum TodoStatus { Pending, Done }
    
    public class TodoItem
    {
        public int Id { get; set; }

        public string Task { get; set; }

        public int Difficulty { get; set; }

        public DateTime DueDate { get; set; }

        public TodoStatus Status { get; set; }

        public override string ToString()
        {
            return $"{Task} by {DueDate:yyyy-MM-dd} (diff. {Difficulty}, {Status})";
        }
    }
}
