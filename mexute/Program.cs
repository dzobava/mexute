using System;

class Student
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }
    public double GPA { get; set; }

    public Student()
    {
        Id = 0;
        FirstName = "Unknown";
        LastName = "Unknown";
        Age = 0;
        GPA = 0.0;
    }

    public Student(int id, string firstName, string lastName, int age, double gpa)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Age = age;
        GPA = gpa;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Name: {FirstName} {LastName}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"GPA: {GPA}");
    }

    public bool IsExcellentStudent()
    {
        return GPA >= 3.5;
    }

    public static string UniversityName()
    {
        return "Georgian Technical University";
    }
}

class Program
{
    static void Main()
    {
        Student student1 = new Student();

        Student student2 = new Student(
            1,
            "Nika",
            "dzobava",
            20,
            3.8
        );

        student2.DisplayInfo();
        Console.WriteLine("Excellent Student: " + student2.IsExcellentStudent());
        Console.WriteLine("University: " + Student.UniversityName());
    }
}