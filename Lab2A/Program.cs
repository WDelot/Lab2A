using System;
using System.Collections.Generic;

namespace Lab2_Interfaces_Classes
{
    // Виконав: Дубров Денис, студент групи ІПЗ-41/1
    // Варіант: 7
    // Завдання: Створити інтерфейс Садове дерево і класи Яблуня, Вишня, Груша, які реалізують даний інтерфейс.
    // За допомогою конструктора автоматично встановити номер кожного дерева.
    // Прийняти рішення про пересадку кожного дерева в залежності від віку і плодоношення.

    public interface IGardenTree
    {
        int TreeNumber { get; }
        string Species { get; }
        int Age { get; set; }
        double FruitYieldKg { get; set; }

        bool ShouldTransplant();
        void ShowInfo();
    }

    public abstract class GardenTreeBase : IGardenTree
    {
        private static int _nextNumber = 1;

        public int TreeNumber { get; }
        public string Species { get; protected set; }
        public int Age { get; set; }
        public double FruitYieldKg { get; set; }

        protected GardenTreeBase(string species, int age, double fruitYieldKg)
        {
            TreeNumber = _nextNumber++;
            Species = species;
            Age = age;
            FruitYieldKg = fruitYieldKg;
        }

        public abstract bool ShouldTransplant();

        public virtual void ShowInfo()
        {
            string decision = ShouldTransplant() ? "ПОТРІБНА ПЕРЕСАДКА" : "пересадка не потрібна";
            Console.WriteLine($"Дерево №{TreeNumber,-2} | {Species,-8} | Вік: {Age,2} р. | Плодоношення: {FruitYieldKg,5:F1} кг | Рішення: {decision}");
        }
    }

    public class AppleTree : GardenTreeBase
    {
        public string Sort { get; set; }

        public AppleTree(int age, double fruitYieldKg, string sort = "Голден")
            : base("Яблуня", age, fruitYieldKg)
        {
            Sort = sort;
        }

        public override bool ShouldTransplant()
        {
            // Яблуню доцільно пересаджувати, якщо їй від 2 до 12 років і плодоношення < 15 кг
            return Age >= 2 && Age <= 12 && FruitYieldKg < 15.0;
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"           └─ Сорт: {Sort}");
        }
    }

    public class CherryTree : GardenTreeBase
    {
        public bool IsSweet { get; set; }

        public CherryTree(int age, double fruitYieldKg, bool isSweet = true)
            : base("Вишня", age, fruitYieldKg)
        {
            IsSweet = isSweet;
        }

        public override bool ShouldTransplant()
        {
            // Вишню пересаджують, якщо їй від 1 до 8 років і плодоношення < 8 кг
            return Age >= 1 && Age <= 8 && FruitYieldKg < 8.0;
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"           └─ Тип: {(IsSweet ? "солодка" : "кисла")}");
        }
    }

    public class PearTree : GardenTreeBase
    {
        public double HeightMeters { get; set; }

        public PearTree(int age, double fruitYieldKg, double heightMeters = 3.5)
            : base("Груша", age, fruitYieldKg)
        {
            HeightMeters = heightMeters;
        }

        public override bool ShouldTransplant()
        {
            // Грушу пересаджують, якщо їй від 2 до 10 років і плодоношення < 12 кг
            return Age >= 2 && Age <= 10 && FruitYieldKg < 12.0;
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"           └─ Висота: {HeightMeters:F1} м");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Лабораторна робота №2 (Варіант 7) — Дубров Денис, група ІПЗ-41/1");
            Console.WriteLine("Інтерфейс «Садове дерево», класи «Яблуня», «Вишня», «Груша»\n");

            List<IGardenTree> garden = new List<IGardenTree>
            {
                new AppleTree(5, 10.5, "Фуджі"),
                new AppleTree(15, 28.0, "Антонівка"),
                new CherryTree(3, 5.2, false),
                new CherryTree(9, 14.0, true),
                new PearTree(4, 9.0, 3.2),
                new PearTree(7, 18.5, 4.8)
            };

            foreach (var tree in garden)
            {
                tree.ShowInfo();
            }
        }
    }
}
