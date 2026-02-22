using System;
using System.Collections.Generic;

namespace Module_5_Prototype
{
    public enum PaymentMethod
    {
        Card,
        ApplePay
    }

    public class Product : ICloneable
    {
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public Product() { }

        public Product(string name, decimal price, int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        public object Clone()
        {
            return new Product(Name, Price, Quantity);
        }

        public decimal Total => Price * Quantity;

        public class Discount : ICloneable
        {
            public string Title { get; set; } = "";
            public decimal Percent { get; set; }

            public Discount() { }

            public Discount(string title, decimal percent)
            {
                Title = title;
                Percent = percent;
            }

            public object Clone()
            {
                return new Discount(Title, Percent);
            }
        }
        public class Order : ICloneable
        {
            public List<Product> Products { get; set; } = new List<Product>();
            public List<Discount> Discounts { get; set; } = new List<Discount>();

            public decimal DeliveryCost { get; set; }
            public PaymentMethod Payment { get; set; }

            public Order() { }

            public Order(List<Product> products, decimal deliveryCost, List<Discount> discounts, PaymentMethod payment)
            {
                Products = products ?? new List<Product>();
                DeliveryCost = deliveryCost;
                Discounts = discounts ?? new List<Discount>();
                Payment = payment;
            }

            // Глубокое клонирование
            public object Clone()
            {
                var productsCopy = new List<Product>(Products.Count);
                foreach (var p in Products)
                    productsCopy.Add((Product)p.Clone());

                var discountsCopy = new List<Discount>(Discounts.Count);
                foreach (var d in Discounts)
                    discountsCopy.Add((Discount)d.Clone());

                return new Order(productsCopy, DeliveryCost, discountsCopy, Payment);
            }

            public decimal ProductsSum()
            {
                decimal sum = 0;
                foreach (var p in Products) sum += p.Total;
                return sum;
            }

            public decimal DiscountsAmount(decimal baseSum)
            {
                decimal totalPercent = 0;
                foreach (var d in Discounts) totalPercent += d.Percent;

                if (totalPercent < 0) totalPercent = 0;
                if (totalPercent > 100) totalPercent = 100;

                return baseSum * (totalPercent / 100m);
            }

            public decimal Total()
            {
                var baseSum = ProductsSum();
                var discount = DiscountsAmount(baseSum);
                return (baseSum - discount) + DeliveryCost;
            }

            public void Print(string title)
            {
                Console.WriteLine($"=== {title} ===");
                Console.WriteLine($"Оплата: {Payment}");
                Console.WriteLine($"Доставка: {DeliveryCost}");
                Console.WriteLine("Товары:");
                foreach (var p in Products)
                    Console.WriteLine($"- {p.Name} x{p.Quantity} = {p.Total}");

                Console.WriteLine("Скидки:");
                if (Discounts.Count == 0) Console.WriteLine("- нет");
                else
                {
                    foreach (var d in Discounts)
                        Console.WriteLine($"- {d.Title}: {d.Percent}%");
                }

                Console.WriteLine($"Итого: {Total()}");
                Console.WriteLine();
            }
        }
    }
}