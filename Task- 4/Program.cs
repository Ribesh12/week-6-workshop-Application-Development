using System;
using System.Collections.Generic;
using System.Linq;

class Book
{
    public string Title { get; set; }
    public double Price { get; set; }
}

class Student
{
    public string Name { get; set; }
}

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
        var squared = numbers.Select(n => n * n);
        foreach (var n in squared) Console.WriteLine(n);

        List<Book> books = new List<Book>
        {
            new Book { Title = "Book 1a", Price = 800 },
            new Book { Title = "Book 2b", Price = 1500 },
            new Book { Title = "Book 3c", Price = 1200 },
            new Book { Title = "Book 4d", Price = 500 }
        };
        var premiumBooks = books.Where(b => b.Price > 1000);
        foreach (var b in premiumBooks) Console.WriteLine(b.Title);

        List<Student> students = new List<Student>
        {
            new Student { Name = "Aayush" },
            new Student { Name = "Nisha" },
            new Student { Name = "Ramesh" },
            new Student { Name = "Priya" },
            new Student { Name = "Anil" },
            new Student { Name = "Kiran" },
            new Student { Name = "Sonal" },
            new Student { Name = "Rajesh" }
        };
        var sortedStudents = students.OrderBy(s => s.Name);
        foreach (var s in sortedStudents) Console.WriteLine(s.Name);
    }
}