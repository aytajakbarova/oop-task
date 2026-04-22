using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data.SqlTypes;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace oop_task
{
    public class Product
    {
        public string Name { get; set; }
        private decimal price;
        private int stock;
        public decimal Price { get { return price; }
            set
            {
                if (value > 0)


                    price = value;
                else
                    Console.WriteLine("price must be greater than 0");
            }
        }
        public int Stock{


            get { return stock; }
            set
            {
                if (value >= 0)
                    stock = value;
                else
                    Console.WriteLine("stock cannot be negativee");
            }
        }
        public Product(string name, decimal price, int stock)
        {
            Name = name;
            Price = price;
            Stock = stock; } } }
