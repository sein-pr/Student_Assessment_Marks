using System;
    using System.Globalization;

    namespace StudentAssessmentApp
    {
        class Program
        {
            static void Main(string[] args)
            {
                // --- INPUT SECTION ---
                Console.WriteLine("Enter Student Details:");

                Console.Write("Name: ");
                string name = Console.ReadLine() ?? string.Empty;

                Console.Write("Surname: ");
                string surname = Console.ReadLine() ?? string.Empty;

                Console.Write("Student Number: ");
                string studentNumber = Console.ReadLine() ?? string.Empty;

                Console.Write("Year: ");
                string year = Console.ReadLine() ?? string.Empty;

                Console.WriteLine("\nEnter Assessment Marks:");

                double ca1 = ReadDouble("CA 1: ", 0, 100);
                double ca2 = ReadDouble("CA 2: ", 0, 100);
                double ca3 = ReadDouble("CA 3: ", 0, 100);

                // --- CALCULATION SECTION ---
                double average = (ca1 + ca2 + ca3) / 3;

                // --- OUTPUT SECTION ---
                Console.WriteLine("\n----------------------------");
                Console.WriteLine("Output: The student CAs");
                Console.WriteLine("----------------------------");
                Console.WriteLine($"Name           : {name}");
                Console.WriteLine($"Surname        : {surname}");
                Console.WriteLine($"Student Number : {studentNumber}");
                Console.WriteLine($"Year           : {year}");

                Console.WriteLine("\nThe Marks:");
                Console.WriteLine($"CA 1    : {ca1}");
                Console.WriteLine($"CA 2    : {ca2}");
                Console.WriteLine($"CA 3    : {ca3}");

                Console.WriteLine($"\nAVERAGE : {average:F2}"); // F2 rounds to 2 decimal places

                // --- CONDITION SECTION ---
                if (average >= 40)
                {
                    Console.WriteLine("-> You QUALIFY");
                }
                else
                {
                    Console.WriteLine("-> You DON'T QUALIFY");
                }

                Console.WriteLine("----------------------------");
                // Keeps console open
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }

            static double ReadDouble(string prompt, double min = double.MinValue, double max = double.MaxValue)
            {
                while (true)
                {
                    Console.Write(prompt);
                    string? input = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("Input cannot be empty. Try again.");
                        continue;
                    }

                    if (double.TryParse(input, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out double value))
                    {
                        if (value < min || value > max)
                        {
                            Console.WriteLine($"Please enter a number between {min} and {max}.");
                            continue;
                        }

                        return value;
                    }

                    Console.WriteLine("Invalid number format. Use digits and '.' as the decimal separator. Try again.");
                }
            }
        }
    }
