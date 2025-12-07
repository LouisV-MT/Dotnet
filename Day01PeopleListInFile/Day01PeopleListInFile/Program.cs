using System;
using System.Collections.Generic;
using System.IO;

namespace Day01PeopleListInFile
{
    class Program
    {
        
        static List<Person> people = new List<Person>();

        
        const string FilePath = @"C:\Users\Louis\Desktop\Schoolwork\Dotnet\Dotnet\Day01PeopleListInFile\Day01PeopleListInFile\people.txt";

        static void Main(string[] args)
        {
            
            ReadAllPeopleFromFile();

            
            while (true)
            {
                Console.WriteLine("\nWhat do you want to do?");
                Console.WriteLine("1. Add person info");
                Console.WriteLine("2. List persons info");
                Console.WriteLine("3. Find a person by name");
                Console.WriteLine("4. Find all persons younger than age");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddPersonInfo();
                        break;
                    case "2":
                        ListAllPersonsInfo();
                        break;
                    case "3":
                        FindPersonByName();
                        break;
                    case "4":
                        FindPersonYoungerThan();
                        break;
                    case "0":
                        SaveAllPeopleToFile();
                        // This return exits the Main method, stopping the program
                        return;
                    default:
                        Console.WriteLine("Invalid choice try again.");
                        break;
                }
            }
        }


        static void ReadAllPeopleFromFile()
        {
            if (!File.Exists(FilePath))
            {
                Console.WriteLine("Data file not found. Starting with empty list.");
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(FilePath);
                foreach (string line in lines)
                {
                    try
                    {
                        string[] parts = line.Split(';');
                        if (parts.Length != 3) throw new FormatException("Invalid format");

                        Person p = new Person();
                        p.Name = parts[0];
                        p.Age = int.Parse(parts[1]);
                        p.City = parts[2];

                        people.Add(p);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Skipping invalid line '{line}': {ex.Message}");
                    }
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine("Error reading file: " + ex.Message);
            }
        }

        static void AddPersonInfo()
        {
            Console.WriteLine("Adding a person.");
            Person p = new Person();

            try
            {
                Console.Write("Enter name: ");
                p.Name = Console.ReadLine();

                Console.Write("Enter age: ");
                p.Age = int.Parse(Console.ReadLine());

                Console.Write("Enter city: ");
                p.City = Console.ReadLine();

                people.Add(p);
                Console.WriteLine("Person added.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding person: {ex.Message}");
            }
        }

        static void ListAllPersonsInfo()
        {
            Console.WriteLine("Listing all persons");
            foreach (Person p in people)
            {
                Console.WriteLine(p.ToString());
            }
        }

        static void FindPersonByName()
        {
            Console.WriteLine("Enter partial person name:");
            string search = Console.ReadLine().ToLower();

            Console.WriteLine("Matches found:");
            foreach (Person p in people)
            {
                if (p.Name.ToLower().Contains(search))
                {
                    Console.WriteLine(p);
                }
            }
        }

        static void FindPersonYoungerThan()
        {
            Console.WriteLine("Enter maximum age:");
            try
            {
                int maxAge = int.Parse(Console.ReadLine());
                Console.WriteLine("Matches found:");
                foreach (Person p in people)
                {
                    if (p.Age < maxAge)
                    {
                        Console.WriteLine(p);
                    }
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid age format.");
            }
        }

        static void SaveAllPeopleToFile()
        {
            try
            {
                List<string> linesToWrite = new List<string>();
                foreach (Person p in people)
                {
                    linesToWrite.Add($"{p.Name};{p.Age};{p.City}");
                }
                File.WriteAllLines(FilePath, linesToWrite);
                Console.WriteLine("Data saved. Good bye!");
            }
            catch (IOException ex)
            {
                Console.WriteLine("Error saving file: " + ex.Message);
            }
        }
    }
}