using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Text;


namespace Day04Todo
{
    public class TodoContext : DbContext
    {
        public TodoContext() : base("name=TodoContext")
        {
            
        }
        public DbSet<TodoItem> Todos { get; set; }
    }
}
