using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public abstract class Member
    { 
        public int id;
        public string name;
        public string phone;
        public Book [] borrowedBooks;
        protected int borrowIndex;
         public Member (int id, string name, string phone)
        {
            this.id = id;
            this.name = name;
            this.phone = phone;
            borrowedBooks = new Book[10];
            borrowIndex =0;
        }

        public abstract int GetMaxBorrowLimit();
        public void BorrowBook(Book book)
        {
            if(borrowIndex >= GetMaxBorrowLimit())
            {
                Console.WriteLine("Reached max borrow limit!");
                return;
            }
            borrowedBooks[borrowIndex++] = book;
            book.IsBorrowed = true;
        }

        public void ReturnBook(Book book)
        {
            for(int i =0; i < borrowIndex; i++)
            {
                if (borrowedBooks[i].id == book.id)
                {
                    borrowedBooks[i] = borrowedBooks[borrowIndex - 1];
                    borrowedBooks[borrowIndex - 1] = null;
                    borrowIndex--;
                    book.IsBorrowed = false;
                    return;
                    
                }

            }
        }
        public int GetBorrowedCount()
        {
            return borrowIndex;
        }
        public static bool operator >(Member m1, Member m2)
        {
            return m1.GetBorrowedCount() > m2.GetBorrowedCount();
        }

        public static bool operator <(Member m1, Member m2)
        {
            return m1.GetBorrowedCount() < m2.GetBorrowedCount();
        }

        public static int operator +(Member m1, Member m2)
        {
            return m1.GetBorrowedCount() + m2.GetBorrowedCount();
        }









    }
}
