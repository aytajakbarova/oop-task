using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace oop_task
{
    public class Order
    {
        public Customer Customer { get; set; }
        public Product Product { get; set; }
        private int quantity;
        public int Quantity
        {
            get { return quantity; }
            set
            {
                if (value > 0)
                    quantity = value;
                else
                    Console.WriteLine("quantity must be greater than 0");
            }
        }
        public decimal Total Price{
            get { return Product.Price * Quantity; }
        } public Order(Customer customer, Product product, int quantity)
        {
            if (product.stock < quantity)
            {
                Console.WriteLine("not enough stock");
                return;
            }
            Customer = customer;
            Product = product;
            Quantity = quantity;
            Product.stock -= quantity;
        }
    } }
