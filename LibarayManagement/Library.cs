using System.Collections.Generic;
namespace LogicalTestinng.LibarayManagement;

public class Library
{
    public class Books
    {
        public string title { get; set; }
        public string author { get; set; }
        public string genre { get; set; }
        public string availabilityStatus { get; set; }
        public DateTime dateAvailabilty {get; set;}
    }
    
    //borrow a book 
    public string BorrowBook(Books book)
    {
        try
        {
            if (book.availabilityStatus.Equals("available"))
            {
                book.availabilityStatus = "unavailable";
                return book.title;
            }
            else
            {
                throw new Exception("book is unavailable");
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        return "";
    }

    public Library()
    {
        List<Books> booksList = new List<Books>();

        Console.WriteLine("Enter the number of books to add ");
        int numberOfBooks = Convert.ToInt32(Console.ReadLine());
        //adding to custom object
        for (int i = 0; i < numberOfBooks; i++)
        {
            Console.WriteLine("Enter book title");
            string? title = Console.ReadLine();
            Console.WriteLine("Enter book author");
            string? author = Console.ReadLine();
            Console.WriteLine("Enter book genre");
            string? genre = Console.ReadLine();
            Console.WriteLine("Enter book availabilityStatus");
            string? availabilityStatus = Console.ReadLine();
            string? availabilityDate;
            if (availabilityStatus.Equals("unavailable"))
            {
                Console.WriteLine("Enter book availability date");
                availabilityDate = Console.ReadLine();
                booksList.Add(new Books(){title = title,author = author,genre = genre,availabilityStatus = availabilityStatus,dateAvailabilty = availabilityDate});
            }
            
            booksList.Add(new Books(){title = title,author = author,genre = genre,availabilityStatus = availabilityStatus});
        }
        
        //search 
        
        Console.WriteLine("Enter title, author, or genre to search book");
        string? toSearch = Console.ReadLine();

        foreach (var books in booksList)
        {
            try
            {
                if (toSearch.Equals(books.title))
                if (toSearch.Equals(books.title))
                {
                    Console.WriteLine($"Books Title {books.title} & Books author {books.author} & Genre {books.genre} & availability Status {books.availabilityStatus} ");
                    if (books.availabilityStatus.Equals("unavailable"))
                    {
                        Console.WriteLine($"Book is available on {books.dateAvailabilty}");
                        break;
                    }
                    else
                    {
                    Console.WriteLine("Do you want to borrow book ?(yes or no) ");
                    string? borrowOrNot = Console.ReadLine();
                    if (borrowOrNot.Equals("yes"))
                    {
                        string booking = BorrowBook(books);
                        Console.WriteLine($"The book {booking} is booked successfully");
                    }
                    else if(borrowOrNot.Equals("no"))
                    {
                        Console.WriteLine("Thank you for visiting lib!!");
                    }
                    else
                    {
                        throw new Exception("Invalid input");
                    }
                    }
                }

                else if (toSearch.Equals(books.author))
                {
                    Console.WriteLine($"Books Title {books.title} & Books author {books.author} & Genre {books.genre} & availability Status {books.availabilityStatus} ");
                    if (books.availabilityStatus.Equals("unavailable"))
                    {
                        Console.WriteLine($"Book is available on {books.dateAvailabilty}");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Do you want to borrow book ?(yes or no)");
                        string? borrowOrNot = Console.ReadLine();
                        if (borrowOrNot.Equals("yes"))
                        {
                            string booking = BorrowBook(books);
                            Console.WriteLine($"The book {booking} is booked successfully");
                        }
                        else if(borrowOrNot.Equals("no"))
                        {
                            Console.WriteLine("Thank you for visiting lib!!");
                        }
                        else
                        {
                            throw new Exception("Invalid input");
                        }
                    }
                }
                else if (toSearch.Equals(books.genre))
                {
                    Console.WriteLine($"Books Title {books.title} & Books author {books.author} & Genre {books.genre} & availability Status {books.availabilityStatus} ");
                    if (books.availabilityStatus.Equals("unavailable"))
                    {
                        Console.WriteLine($"Book is available on {books.dateAvailabilty}");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Do you want to borrow book ?(yes or no)");
                        string? borrowOrNot = Console.ReadLine();
                        if (borrowOrNot.Equals("yes"))
                        {
                            string booking = BorrowBook(books);
                            Console.WriteLine($"The book {booking} is booked successfully");
                        }
                        else if(borrowOrNot.Equals("no"))
                        {
                            Console.WriteLine("Thank you for visiting lib!!");
                        }
                        else
                        {
                            throw new Exception("Invalid input");
                        }
                    }
                }
                
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
        
    }
}