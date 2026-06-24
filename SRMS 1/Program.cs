using System;

class Student
{
    public string FullName;
    public string StudentID;
    public string Programme;
    public string Level;
    public int[] Scores = new int[5];

    public int TotalScore()
    {
        int total = 0;

        for (int i = 0; i < Scores.Length; i++)
        {
            total += Scores[i];
        }

        return total;
    }

    public double AverageScore()
    {
        return (double)TotalScore() / Scores.Length;
    }

    public string Grade()
    {
        double average = AverageScore();

        if (average >= 80)
            return "A";
        else if (average >= 70)
            return "B";
        else if (average >= 60)
            return "C";
        else if (average >= 50)
            return "D";
        else
            return "F";
    }

    public string Status()
    {
        return AverageScore() >= 50 ? "Passed" : "Failed";
    }
}

class Program
{
    static Student[] students = new Student[3];

    static string[] courses =
    {
        "Programming with C#",
        "Database Systems",
        "Computer Networks",
        "Web Development",
        "Mathematics for Computing"
    };

    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n===== STUDENT RESULTS PROCESSING SYSTEM =====");
            Console.WriteLine("1. Enter Student Results");
            Console.WriteLine("2. View Student Report");
            Console.WriteLine("3. Exit");
            Console.Write("Choose an option: ");

            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    EnterStudentResults();
                    break;

                case 2:
                    ViewStudentReport();
                    break;

                case 3:
                    Console.WriteLine("\nThank you for using the Student Results Processing System.");
                    break;

                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }

        } while (choice != 3);
    }

    static void EnterStudentResults()
    {
        for (int i = 0; i < students.Length; i++)
        {
            students[i] = new Student();

            Console.WriteLine($"\nEnter details for Student {i + 1}");

            Console.Write("Enter Full Name: ");
            students[i].FullName = Console.ReadLine();

            Console.Write("Enter Student ID: ");
            students[i].StudentID = Console.ReadLine();

            Console.Write("Enter Programme: ");
            students[i].Programme = Console.ReadLine();

            Console.Write("Enter Level: ");
            students[i].Level = Console.ReadLine();

            for (int j = 0; j < courses.Length; j++)
            {
                int score;

                do
                {
                    Console.Write($"Enter score for {courses[j]}: ");
                    score = Convert.ToInt32(Console.ReadLine());

                    if (score < 0 || score > 100)
                    {
                        Console.WriteLine("Invalid score. Score must be between 0 and 100.");
                    }

                } while (score < 0 || score > 100);

                students[i].Scores[j] = score;
            }
        }

        Console.WriteLine("\nStudent records saved successfully.");
    }

    static void ViewStudentReport()
    {
        Console.WriteLine("\n===== STUDENT RESULTS REPORT =====");

        if (students[0] == null)
        {
            Console.WriteLine("No student records available.");
            return;
        }

        foreach (Student student in students)
        {
            Console.WriteLine("\n------------------------------------");
            Console.WriteLine($"Student Name: {student.FullName}");
            Console.WriteLine($"Student ID: {student.StudentID}");
            Console.WriteLine($"Programme: {student.Programme}");
            Console.WriteLine($"Level: {student.Level}");

            Console.WriteLine();

            for (int i = 0; i < courses.Length; i++)
            {
                Console.WriteLine($"{courses[i]}: {student.Scores[i]}");
            }

            Console.WriteLine();
            Console.WriteLine($"Total Score: {student.TotalScore()}");
            Console.WriteLine($"Average Score: {student.AverageScore():F1}");
            Console.WriteLine($"Grade: {student.Grade()}");
            Console.WriteLine($"Status: {student.Status()}");
        }
    }
}