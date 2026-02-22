using System;
using System.Collections.Generic;
using static Module_5_Prototype.Product;

namespace Module_5_Prototype
{
    class Program
    {
        static void Main()
        {

            var prototype = new Order
            {
                DeliveryCost = 1500m,
                Payment = PaymentMethod.Card,
                Products = new List<Product>
                {
                    new Product("Наушники", 12000m, 1),
                    new Product("Кабель USB-C", 2500m, 2)
                },
                Discounts = new List<Discount>
                {
                    new Discount("NEW", 10m)
                }
            };

            prototype.Print("Прототип");


            var orderA = (Order)prototype.Clone();
            orderA.Payment = PaymentMethod.ApplePay;
            orderA.Products[0].Quantity = 2; 
            orderA.Discounts.Add(new Discount("VIP", 5m));

            orderA.Print("Заказ A (клон)");

            prototype.Print("Прототип после изменений в клоне");

            var orderB = (Order)prototype.Clone();
            orderB.DeliveryCost = 0m;
            orderB.Discounts.Clear();
            orderB.Products.Add(new Product("Чехол", 3000m, 1));

            orderB.Print("Заказ B (клон)");
        }
    }
}