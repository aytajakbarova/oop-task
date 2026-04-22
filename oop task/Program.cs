using oop_task;

class Program 
{ static void Main ()
    {
        Customer customer = new Customer("aytac", 300, "aytac.com");
        Phone phone = new Phone("nokia", 1000, 40, "apple", 250);
        Order order=new Order(customer,phone,5);
        Console.WriteLine(customer.Name);
        Console.WriteLine(phone.Name);
        Console.WriteLine("Remaining Stock:" + phone.Stock);
        Console.WriteLine("Total Price:" + order.TotalPrice);


    }
}

