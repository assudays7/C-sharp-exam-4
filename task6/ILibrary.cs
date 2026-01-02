using System;

namespace task6;

interface  ILibrary
{
    Book book { get; set; }
    Book author { get; set; }

    void AddBook (Book book)
    {
        System.Console.WriteLine("dobavleniye kniga :");
    }
    

    void DisplayBooks (Book book);

    void UpdateBook (Book book );

    void DeleteBook()
    {
         System.Console.WriteLine(DeleteBook);
    }

    void SearchByTitle (Book searchbook)
    {
        if (searchbook == book)
        {
            System.Console.WriteLine(SearchByTitle);
        }
        else
        {
            System.Console.WriteLine("Not found !!!");
        }
    }

    void SearchByAuthor(Book book)
    {
        var ss = SearchByAuthor.Book;

        foreach (var searchbook in library)
        {
            continue ;
        }

        if  (SearchByAuthor == author )
        {
            System.Console.WriteLine(SearchByAuthor);

        }

        else
        {
            System.Console.WriteLine("Not found !!!");
        }
    }



}

// ILibrary.AddBook;
// ILibrary.DisplayBooks;
// ILibrary.;
// ;
// ILibrary.AddBook;


    