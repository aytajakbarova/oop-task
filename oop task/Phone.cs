using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace oop_task
{
    public class Phone : Product 

    {
        public string Brand  { get; set; }
        public int Storage { get; set; }
        public Phone(string name,decimal  price,int storage,int stock,string brand)
            :base(name, price, stock)
        {
            Brand=brand;
            Storage=storage;
        }
    }
}
