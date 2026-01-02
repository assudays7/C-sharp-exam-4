using System;

namespace task6;

Library library = new Library()
{


    

};

public class Library
{

    void AddBook(Book book) => ILibrary.AddBook();

    void DisplayBooks(Book book){}

    
    void UpdateBook(Book book){}

    void DeleteBook (Book book){}

    void SearchByTitle (Book book){}

    void SearchByAuthor (Book book){}
    
    
    
    try
    {
        
    }
    catch (Exception)
    {
        System.Console.WriteLine();
    };


    object addBook = Library.AddBook;
}
