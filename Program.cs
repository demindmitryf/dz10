
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Student
{
    public string Name;
    public string Group;

    public Student(string name, string group)
    {
        Name = name;
        Group = group;
    }

    public override string ToString()
    {
        return Name + " (" + Group + ")";
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Задача 1. Розыгрыш студентов для мероприятий.");
        Console.WriteLine("Введите название мероприятия, дату и количество участников от каждой группы.");

        string studentsFile = "students.txt";
        string historyFile = "events.txt";

        if (!File.Exists(studentsFile))
        {
            File.WriteAllLines(studentsFile, new string[]
            {
                "Иванов Иван;ПИ-11",
                "Петров Петр;ПИ-11",
                "Сидоров Сидор;ПИ-11",
                "Смирнов Алексей;ПИ-12",
                "Кузнецов Максим;ПИ-12",
                "Попов Андрей;ПИ-12",
                "Васильев Артем;ПИ-13",
                "Михайлов Илья;ПИ-13",
                "Федоров Олег;ПИ-13"
            });
        }

        List<Student> students = File.ReadAllLines(studentsFile)
            .Where(x => x.Contains(";"))
            .Select(x => x.Split(';'))
            .Select(x => new Student(x[0], x[1]))
            .ToList();

        Console.Write("Название мероприятия: ");
        string eventName = Console.ReadLine();

        Console.Write("Дата: ");
        string date = Console.ReadLine();

        Console.Write("Количество участников от группы: ");
        int count = int.Parse(Console.ReadLine());

        List<string> previousEvents = File.Exists(historyFile)
            ? File.ReadAllLines(historyFile).ToList()
            : new List<string>();

        HashSet<string> lastThree = new HashSet<string>();

        int eventBlocks = 0;

        for (int i = previousEvents.Count - 1;
             i >= 0 && eventBlocks < 3; i--)
        {
            if (previousEvents[i].StartsWith("Мероприятие:"))
            {
                eventBlocks++;
            }
            else if (previousEvents[i].StartsWith("Участник:"))
            {
                string name = previousEvents[i]
                    .Substring("Участник:".Length).Trim();

                if (name.Contains(";"))
                    name = name.Split(';')[0].Trim();

                lastThree.Add(name);
            }
        }

        if (students.Select(s => s.Group).Distinct().Count() < 2)
        {
            Console.WriteLine("Необходимо минимум две группы.");
            return;
        }

        Random random = new Random();

        List<Student> selected = new List<Student>();

        foreach (var group in students.GroupBy(s => s.Group))
        {
            List<Student> candidates = group
                .OrderBy(s => lastThree.Contains(s.Name) ? 1 : 0)
                .ThenBy(s => random.Next())
                .ToList();

            selected.AddRange(candidates.Take(count));
        }

        using (StreamWriter writer = new StreamWriter(historyFile, true))
        {
            writer.WriteLine("Мероприятие: " + eventName);
            writer.WriteLine("Дата розыгрыша: " + date);

            foreach (Student student in selected)
            {
                writer.WriteLine(
                    "Участник: " + student.Name +
                    "; Группа: " + student.Group);

                Console.WriteLine(student);
            }

            writer.WriteLine();
        }

        Console.WriteLine("Результат записан в events.txt");
    }
}
