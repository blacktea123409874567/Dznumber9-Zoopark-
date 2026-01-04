using System.ComponentModel;
using System.ComponentModel.Design;
using System.Runtime.CompilerServices;

namespace Dznumber9_zoopark_
{
    class Program
    {
        static void Main(String[] args)
        {
            Animal[] Zoopark0 =
            {
                new Elefan
                {
                    Name = "jojo",
                    Age = 1
                },
                new Bear
                {
                    Name = "nebeliy",
                    Age  = 8
                },
                new Bear
                {
                    Name =  "kakoito chel",
                    Age = 9
                }

            };
            Animal[] Zoopark1 =
            {
                new Elefan
                {
                    Name = "jo",
                    Age = 1
                },
                new Bear
                {
                    Name = "beliy",
                    Age  = 8
                },
                new Elefan
                {
                    Name =  "mama jo",
                    Age = 22
                },
                new Elefan
                {
                    Name =  "papa jo",
                    Age = 23
                },
                new Cat
                {
                    Name =  "oh rana",
                    Age = 3
                },
                new Cat
                {
                    Name =  "oh pozdno",
                    Age = 39
                }
            };

            Console.WriteLine("system feeding");
            int index = 0;
            foreach (var z in Zoopark0)
            {

                Console.WriteLine($"{index}. feed {z.Name} - {z.Age}");
                index++;
            }
            Console.WriteLine();
            foreach (var z in Zoopark1)
            {

                Console.WriteLine($"{index}. feed {z.Name} - {z.Age}");
                index++;
            }
            Console.WriteLine();
            index = 0;

            Console.WriteLine("=== find system ===");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("choose Type:");
            Console.WriteLine("1. Cat");
            Console.WriteLine("2. Bear");
            Console.WriteLine("3. Elefan");
            string choose= Console.ReadLine();
            Type targetType = null;

            switch (choose)
            {
                case "1":
                    targetType = typeof(Cat);
                    break;
                case "2":
                    targetType = typeof(Bear);
                    break;
                case "3":
                    targetType = typeof(Elefan);
                    break;
                default:
                    Console.WriteLine("Invalid choice!");
                    return;
            }
            Console.WriteLine("enter name");
            string findname = Console.ReadLine();
            Console.WriteLine();
            Console.WriteLine("enter age");
            int findage = int.Parse(Console.ReadLine());
            bool found = false;

            foreach (var z in Zoopark0)
            {
                if (z.GetType() == targetType && z.Name == findname && z.Age == findage)
                {
                    Console.WriteLine($"Found in Zoopark0: {z}");
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                foreach (var z in Zoopark1)
                {
                    if (z.GetType() == targetType && z.Name == findname && z.Age == findage)
                    {
                        Console.WriteLine($"Found in Zoopark1: {z}");
                        found = true;
                        break;
                    }
                }
            }

            if (!found)
            {
                Console.WriteLine("Animal not found!");
            }
        }




    }
}