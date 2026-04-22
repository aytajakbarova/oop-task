using System;
using System.Collections.Generic;
using System.Text;

namespace oop_task
{
    public class User
    {
        private string email;
        public string Name { get; set; }
        public string Email
        {
            get { return email; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("email cannot be empty");
                    return;
                }
                email = value;
            }

        }
        public User(string name, string email)
        {
            Name = name;
            Email = email;
        }
    } 
}
