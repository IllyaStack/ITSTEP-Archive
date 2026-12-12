using System;

public delegate void ExamDelegate(string task);

public class Student
{
    public string Name { get; set; }
    public DateTime BirthDate { get; set; }

    public Student(string name, DateTime birthDate)
    {
        Name = name;
        BirthDate = birthDate;
    }

    public void Exam(string task)
    {
        Console.WriteLine($"Student {Name}, born on {BirthDate.ToShortDateString()}, is taking an exam on: {task}");
    }
}

public class Teacher
{
    public event ExamDelegate ExamEvent;

    public void ExamStudents(string task)
    {
        if (ExamEvent != null)
        {
            Console.WriteLine("Starting exam for all students...");
            ExamEvent(task);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Declare an array of 3 Student objects
        Student[] students = new Student[3];
        students[0] = new Student("Ivanov Ivan", new DateTime(2000, 5, 10));
        students[1] = new Student("Petrov Petr", new DateTime(1999, 3, 15));
        students[2] = new Student("Sidorov Sidr", new DateTime(2001, 7, 20));

        // Create a Teacher object
        Teacher teacher = new Teacher();

        // Subscribe each student's Exam method to the ExamEvent
        teacher.ExamEvent += students[0].Exam;
        teacher.ExamEvent += students[1].Exam;
        teacher.ExamEvent += students[2].Exam;

        // Start the exam
        teacher.ExamStudents("Math Exam");

        // Unsubscribe the first student and run the exam again
        Console.WriteLine("\nUnsubscribing the first student...\n");
        teacher.ExamEvent -= students[0].Exam;
        teacher.ExamStudents("Physics Exam");
    }
}
