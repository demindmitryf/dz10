
using System;
using System.Collections;

namespace BuildingWork
{
    public class Building
    {
        private static int counter = 0;

        public int Number { get; private set; }
        public int Floors { get; private set; }
        public double Height { get; private set; }
        public int Apartments { get; private set; }

        internal Building(int floors, double height, int apartments)
        {
            Number = ++counter;
            Floors = floors;
            Height = height;
            Apartments = apartments;
        }

        public void Show()
        {
            Console.WriteLine("Номер здания: " + Number);
            Console.WriteLine("Этажей: " + Floors);
            Console.WriteLine("Высота: " + Height);
            Console.WriteLine("Квартир: " + Apartments);
        }
    }

    public class Creator
    {
        private static Hashtable buildings = new Hashtable();

        private Creator()
        {
        }

        public static int CreateBuild(int floors, double height, int apartments)
        {
            Building build = new Building(floors, height, apartments);
            buildings.Add(build.Number, build);
            return build.Number;
        }

        public static int CreateBuild(int floors, double height)
        {
            Building build = new Building(floors, height, 0);
            buildings.Add(build.Number, build);
            return build.Number;
        }

        public static Building GetBuild(int number)
        {
            return buildings[number] as Building;
        }

        public static void DeleteBuild(int number)
        {
            buildings.Remove(number);
        }
    }

    class Program
    {
        static void Main()
        {
            int first = Creator.CreateBuild(9, 27.5, 36);
            int second = Creator.CreateBuild(5, 15);

            Creator.GetBuild(first).Show();
            Creator.GetBuild(second).Show();

            Creator.DeleteBuild(first);

            Console.WriteLine("Первое здание удалено");

            Console.ReadKey();
        }
    }
}
