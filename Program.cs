
using System;
using System.Collections.Generic;

class Person
{
    public string Name;
    public string Hobby;

    public Person(string name, string hobby)
    {
        Name = name;
        Hobby = hobby;
    }

    public void React(string eventName)
    {
        Console.WriteLine(
            Name + ": Отличная новость! Это связано с моим увлечением — " + Hobby);
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Задача 2. Отслеживание событий по интересам.");
        Console.WriteLine("Введите событие: сериал, концерт, футбол или игры.");

        List<Person> people = new List<Person>
        {
            new Person("Алексей", "сериалы"),
            new Person("Мария", "музыка"),
            new Person("Иван", "футбол"),
            new Person("Олег", "игры")
        };

        Console.Write("Событие: ");
        string eventName = Console.ReadLine().ToLower();

        Dictionary<string, string> eventHobbies =
            new Dictionary<string, string>
        {
            { "сериал", "сериалы" },
            { "концерт", "музыка" },
            { "футбол", "футбол" },
            { "игры", "игры" }
        };

        if (!eventHobbies.ContainsKey(eventName))
        {
            Console.WriteLine("Такого события нет в списке.");
            return;
        }

        string hobby = eventHobbies[eventName];

        bool found = false;

        foreach (Person person in people)
        {
            if (person.Hobby == hobby)
            {
                person.React(eventName);
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Людей с таким увлечением нет.");
        }
    }
}
