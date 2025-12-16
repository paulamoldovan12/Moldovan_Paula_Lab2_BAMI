using Microsoft.EntityFrameworkCore;
using Moldovan_Paula_Lab2.Models;

namespace Moldovan_Paula_Lab2.Data
{
    public class DbInitializer
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new Moldovan_Paula_Lab2Context(serviceProvider.GetRequiredService<DbContextOptions<Moldovan_Paula_Lab2Context>>()))
            {
                if (context.Book.Any())
                {
                    return;   // BD a fost creata anterior 
                }

                var authors = new[] {
                    new Author { FirstName = "Mihail", LastName = "Sadoveanu" },
                    new Author { FirstName = "George", LastName = "Calinescu" },
                    new Author { FirstName = "Mircea", LastName = "Eliade" }
                };
                context.Author.AddRange(authors);
                context.SaveChanges();

                var genres = new[] { 
                    new Genre { Name = "Roman" }, 
                    new Genre { Name = "Nuvelă" }, 
                    new Genre { Name = "Poezie" } 
                }; 
                context.Genre.AddRange(genres); 
                context.SaveChanges();

                context.Book.AddRange(
                    new Book{Title = "Baltagul", AuthorID = authors[0].ID, Price = Decimal.Parse("22"), GenreID = genres[0].ID }, 
                    new Book{Title = "Enigma Otiliei", AuthorID = authors[1].ID, Price = Decimal.Parse("18"), GenreID = genres[0].ID }, 
                    new Book{Title = "Maytrei", AuthorID = authors[2].ID, Price = Decimal.Parse("27"), GenreID = genres[0].ID } 
                );
                   
                context.Customer.AddRange(
                    new Customer{
                        Name = "Popescu Marcela",
                        Adress = "Str. Plopilor, nr. 24",
                        BirthDate = DateTime.Parse("1979-09-01")
                    },
                    new Customer{
                        Name = "Mihailescu Cornel",
                        Adress = "Str. Bucuresti, nr. 45,ap. 2",
                        BirthDate=DateTime.Parse("1969 - 07 - 08")
                    } 
                 );
                context.SaveChanges();
            }
        }

    }
}

