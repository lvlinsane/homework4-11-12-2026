using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Queue<Order> orders = new Queue<Order>();

        orders.Enqueue(new Order(1, "Иван", "Ноутбук", 1));
        orders.Enqueue(new Order(2, "Алексей", "Мышь", 2));
        orders.Enqueue(new Order(3, "Мария", "Клавиатура", 1));
        orders.Enqueue(new Order(4, "Дмитрий", "Монитор", 2));
        orders.Enqueue(new Order(5, "Анна", "Наушники", 1));

        Console.WriteLine("Ожидающие заказы:");

        foreach (Order order in orders)
        {
            Console.WriteLine(order);
        }

        if (orders.Count > 0)
        {
            Console.WriteLine("\nСледующий заказ:");
            Console.WriteLine(orders.Peek());
        }

        if (orders.Count > 0)
        {
            Order processedOrder = orders.Dequeue();

            Console.WriteLine("\nОбработан заказ:");
            Console.WriteLine(processedOrder);
        }

        orders.Enqueue(new Order(6, "Сергей", "Принтер", 1));

        Console.WriteLine("\nОчередь после добавления нового заказа:");

        foreach (Order order in orders)
        {
            Console.WriteLine(order);
        }

        Console.WriteLine($"\nКоличество ожидающих заказов: {orders.Count}");
    }
}
