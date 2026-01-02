
using System.ComponentModel.DataAnnotations;
using task6;

Library library = new Library();

Console.WriteLine(library);
Console.WriteLine(library.AddBook);
Console.WriteLine(library.DisplayBook);
Console.WriteLine(library);
Console.WriteLine(library);
Console.WriteLine(library);

Library.AddBook();
Library.DisplayBooks();
Library.UpdateBook();
Library.DeleteBook();
Library.SearchByTitle();
Library.SearchByAuthor();

