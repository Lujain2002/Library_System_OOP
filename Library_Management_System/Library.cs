using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public class Library
    {
        private Book[] books;
        private Member[] members;
        private Transaction[] transactions;

        private int bookIndex = 0;
        private int memberIndex = 0;
        private int transactionIndex = 0;

        public static int TotalBorrowedBooks = 0;

        private IFineCalculator fineCalculator;

        public Library(int bookSize, int memberSize, int transactionSize)
        {
            books = new Book[bookSize];
            members = new Member[memberSize];
            transactions = new Transaction[transactionSize];

            fineCalculator = new FineCalculator();
        }

        public void AddBook(Book book)
        {
            books[bookIndex++] = book;
        }

        public void AddMember(Member member)
        {
            members[memberIndex++] = member;
        }

        public void BorrowBook(int memberId, int bookId)
        {
            Member member = FindMember(memberId);
            Book book = FindBook(bookId);

            if (member == null || book == null || book.IsBorrowed)
            {
                Console.WriteLine("Invalid operation!");
                return;
            }

            member.BorrowBook(book);
            transactions[transactionIndex++] = new Transaction(transactionIndex, book.title, member.name, TransactionType.Borrow);

            TotalBorrowedBooks++;
        }

        public void ReturnBook(int memberId, int bookId, int daysLate)
        {
            Member member = FindMember(memberId);
            Book book = FindBook(bookId);

            if (member == null || book == null)
            {
                Console.WriteLine("Invalid operation!");
                return;
            }

            member.ReturnBook(book);

            double fine = fineCalculator.CalculateFine(daysLate);
            Console.WriteLine($"Fine = {fine}");

            transactions[transactionIndex++] = new Transaction(transactionIndex, book.title, member.name, TransactionType.Return);

            TotalBorrowedBooks--;
        }

        public void PrintTransactions()
        {
            for (int i = 0; i < transactionIndex; i++)
            {
                transactions[i].Display();
            }
        }

        private Book FindBook(int id)
        {
            for (int i = 0; i < bookIndex; i++)
            {
                if (books[i].id == id)
                    return books[i];
            }
            return null;
        }

        private Member FindMember(int id)
        {
            for (int i = 0; i < memberIndex; i++)
            {
                if (members[i].id == id)
                    return members[i];
            }
            return null;
        }
    }
}
