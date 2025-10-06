using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Book book = new Book("1", "2", 3);
            book.DisplayInfo(); 

            Book secondBook = new Book("4", "5");
            secondBook.DisplayInfo();
        }

    }
    public class Book
    {
        public string Title { get; }
        public string Author { get; }
        public int Year { get; }

        public Book(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }

        public Book(string title, string author)
        {
            Title = title;
            Author = author;
            Year = 2024;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}, Author: {Author}, Year: {Year}");
        }
    }

}
