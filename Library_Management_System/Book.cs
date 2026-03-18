using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public class Book
    {
        public int id;
        public string title;
        public string author;
        public double price;
        public bool IsBorrowed;

        public Book(int id, string title,string author, double price)
        {
            this.id = id;
            this.title = title;
            this.author = author;
            this.price = price;
            IsBorrowed = false;
             
        }



        public void display()
        {
            Console.WriteLine($"{id}, {title}, {author}, {price}, {IsBorrowed}");
        }

    }
}
