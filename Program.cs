using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeShop
{
    abstract public class Coffee
    {
        protected string name;
        protected double price;
        protected uint baseCalories;
        protected uint espresso;
        protected uint syrope;
        public abstract void PrintInfo();
        public abstract void Adds(byte type, byte count);

    }

    public class Latte : Coffee
    {
        public Latte()
        {
            base.name = "Латте";
            base.price = 150;
            base.baseCalories = 130;
            base.espresso = 0;
            base.syrope = 0;

        }
        public override void Adds(byte type, byte count)
        {
            if (type == 0)
            {
                price += (50*count);
                baseCalories += (5*(uint)count);
                espresso += count;
            }
            if (type == 1)
            {
                price += (40 * count);
                baseCalories += (50 * (uint)count);
                syrope += count;
            }

        }
        public override void PrintInfo()
        {
            if (syrope == 0 && espresso == 0)
                Console.WriteLine($"\tИнформация о заказе\nНазвание: {name}\nЦена: {price}\nКалорийность: {baseCalories}");
            if (syrope == 0 && espresso != 0)
                Console.WriteLine($"\tИнформация о заказе\nНазвание: {name}\nЦена: {price}\nКалорийность: {baseCalories}\nДобавки:\nПорций эспрессо: {espresso}");
            if (syrope != 0 && espresso == 0)
                Console.WriteLine($"\tИнформация о заказе\nНазвание: {name}\nЦена: {price}\nКалорийность: {baseCalories}\nДобавки:\nПорций сиропа: {syrope}");
            if (syrope != 0 && espresso != 0)
                Console.WriteLine($"\tИнформация о заказе\nНазвание: {name}\nЦена: {price}\nКалорийность: {baseCalories}\nДобавки:\nПорций эспрессо: {espresso}\nПорций сиропа: {syrope}");
        }
    }

    public class Americano : Coffee
    {
        public Americano()
        {
            base.name = "Американо";
            base.price = 100;
            base.baseCalories = 10;
            base.espresso = 0;
            base.syrope = 0;

        }
        public override void Adds(byte type, byte count)
        {
            if (type == 0)
            {
                price += (50 * count);
                baseCalories += (5 * (uint)count);
                espresso += count;
            }
            if (type == 1)
            {
                price += (40 * count);
                baseCalories += (50 * (uint)count);
                syrope += count;
            }

        }
        public override void PrintInfo()
        {
            if (syrope == 0 && espresso == 0)
                Console.WriteLine($"\tИнформация о заказе\nНазвание: {name}\nЦена: {price}\nКалорийность: {baseCalories}");
            else if (syrope == 0 && espresso != 0)
                Console.WriteLine($"\tИнформация о заказе\nНазвание: {name}\nЦена: {price}\nКалорийность: {baseCalories}\nДобавки:\nПорций эспрессо: {espresso}");
            else if (syrope != 0 && espresso == 0)
                Console.WriteLine($"\tИнформация о заказе\nНазвание: {name}\nЦена: {price}\nКалорийность: {baseCalories}\nДобавки:\nПорций сиропа: {syrope}");
            else if (syrope != 0 && espresso != 0)
                Console.WriteLine($"\tИнформация о заказе\nНазвание: {name}\nЦена: {price}\nКалорийность: {baseCalories}\nДобавки:\nПорций эспрессо: {espresso}\nПорций сиропа: {syrope}");
        }
    }

    internal class Program
    {
        
        static void Main(string[] args)
        {
            Console.Clear();
            string answer;
            byte countSyrope = 0, countEsp = 0;
            Coffee myCoffee = null;
            Console.WriteLine("Американо или латте?");
            answer = Console.ReadLine().ToLower();
            if (answer == "американо")
            {
                 myCoffee = new Americano();

            }
            else
            {
                myCoffee = new Latte();
            }
            Console.WriteLine("Нужны добавки?");
            answer = Console.ReadLine().ToLower();
            if (answer == "да")
            {
                Console.WriteLine("Добавить сироп?");
                answer = Console.ReadLine().ToLower();
                if (answer == "да")
                {
                    Console.WriteLine("Какое количество порций?");
                    countSyrope = Byte.Parse(Console.ReadLine());
                    myCoffee.Adds(1, countSyrope);
                }
                Console.WriteLine("Добавить порции эспрессо?");
                answer = Console.ReadLine().ToLower();
                if (answer == "да")
                {
                    Console.WriteLine("Какое количество порций?");
                    countEsp = Byte.Parse(Console.ReadLine());
                    myCoffee.Adds(0, countEsp);
                }
                
            }
            myCoffee.PrintInfo();
            Console.ReadKey();
        }
    }
}
