using System;
using System.Collections.Generic;
using System.Text;

namespace Day01PeopleListInFile
{
    internal class Program
    {
        static List<Person> people = new List<Person>();
        const string FilePath = @"..\..\people.txt";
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

                        static  void AddPersonInfo()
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
                        Console.WriteLine("Good bye!");
                        return; // Exits the method (and program)
                    default:
                        Console.WriteLine("Invalid choice try again.");
                        break;
                }
            }
        }
    }

}
