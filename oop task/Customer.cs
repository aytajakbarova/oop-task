using System;
using System.Collections.Generic;
using System.Text;

namespace oop_task
{
    public class Customer:User
    { public decimal Balance { get; set; }
        public Customer (string name, decimal balance,string email)
            : base(name, email)
        {
            if (balance < 0)
                Console.WriteLine("balans menfi ola bilmez");
            else    
                Balance = balance;
        }
    }
}
