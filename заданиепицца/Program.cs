using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace заданиепицца
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PizzaOrder.SetShopName("додо пицца");
            PizzaOrder.SetDiscount(10);

            PizzaOrder pizza = new PizzaOrder();
            pizza.ProccesOrder();
            PizzaOrder pizza1 = new PizzaOrder("ппепперони",2 , 1000);
            pizza1.ProccesOrder();

            PizzaOrder pizza2 = new PizzaOrder("4 сыра", 1, 760);
            pizza2.ProccesOrder();
            PizzaOrder pizza3 = new PizzaOrder("пицца с ананасом", 2, 500);
            pizza3.ProccesOrder();

            PizzaOrder.PrintStatistics();
            Console.WriteLine();

            Console.WriteLine("скдика 10%");
            PizzaOrder.SetDiscount(20);
            PizzaOrder regularCostumer = new PizzaOrder();
            regularCostumer.ProccesOrder();
            PizzaOrder.PrintStatistics();
        }
        class PizzaOrder
        {
            public string PizzaName;
            public int Quaitity;
            public double PricePerPizza;

            public static double TotalRevenue = 0.00;
            public static int TotalPizzaSold = 0;
            public static string  shopName = "неизвестно";
            public static double DiscountPerent = 0.00;
            

            public PizzaOrder()
            {
                PizzaName = "неизвестно";
                Quaitity = 1;
                PricePerPizza = 0;

            }

            public PizzaOrder(string pizzaName, int quaitity, double pricePerPizza)
            {
                PizzaName = pizzaName;
                Quaitity = quaitity;
                PricePerPizza = pricePerPizza;
            }


            public double CalculateTotalPrice()
            {
                return Quaitity * PricePerPizza;
            }

            public double CalculateDiscountPrice()
            {
                double totalPrice = CalculateTotalPrice();
                return totalPrice * (1-DiscountPerent / 100);
            }

            public void ProccesOrder()
            {
                double discountPrice = CalculateDiscountPrice();
                TotalRevenue += discountPrice;
                TotalPizzaSold += Quaitity;
                PrintInfo();
                Console.WriteLine();
            }

            public void PrintInfo()
            {
                double fullPrice = CalculateTotalPrice();
                double discountedPrice = CalculateDiscountPrice();

                Console.WriteLine($"Пиццерия: {shopName}");
                Console.WriteLine($"Название пиццы : {PizzaName}");
                Console.WriteLine($"цена за пиццу  {PricePerPizza}");
                Console.WriteLine($"Полная стоимость: {fullPrice:F2}");
                Console.WriteLine($"Стоимость со скидкой {discountedPrice}");
                Console.WriteLine($"");
            }

            public static void SetDiscount(double percent)
            {
                if (percent > 30)
                {
                    Console.WriteLine("скидка не может превышать 30%");
                    DiscountPerent = 30;

                }
                else
                {
                    DiscountPerent = percent;
                }
            }


                public static void SetShopName(string name)
            {
                shopName = name;
            }
           
            public static void PrintStatistics()
            {
                Console.WriteLine($"пицц прлдано: {TotalPizzaSold}");
                Console.WriteLine($"общая выручка: {TotalRevenue}");
            }






        }
    }
}
