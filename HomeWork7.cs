using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
class Program
{
    // # 1
    static List<BookInfoViewer> GetBookInfo(ApplicationContext db)
    {
        var data = db.Set<BookInfoViewer>().FromSqlRaw("""
                Select Books.Id as Id, Books.Name as BookName, Authors.Name as AuthorName, Categories.Name as CategoryName, Books.Price as Price, Books.DateOfRelease as DateOfRelease
                FROM Books 
                JOIN Authors ON Books.AuthorId = Authors.Id
                JOIN Categories on Books.CategoryId = Categories.Id
                """).ToList();

        return data;
    }
    // # 2
    static void UpdateBookPrice(ApplicationContext db, string category)
    {
        db.Database.ExecuteSqlInterpolated($"""
            UPDATE Books
            Set Price = Price + (Price * 0.05)
            FROM Books
            JOIN Categories ON Books.CategoryId = Categories.Id
            Where Categories.Name = {category}
            """);
    }
    // # 3
    static void DeleteLowestPricedBook(ApplicationContext db, string category)
    {
        db.Database.ExecuteSqlInterpolated($"""
            DELETE Books
            FROM Books 
            JOIN Categories ON Books.CategoryId = Categories.Id
            WHERE Categories.Name = {category} AND Price = (SELECT MIN(Price) FROM Books)
            """);
    }
    // # 4
    static List<Book> ViewBooksCategorized(ApplicationContext db, int category)
    {
        switch (category)
        {
            case 1:
                var data1 = db.Books.FromSqlRaw("""
                    SELECT * FROM Books
                    WHERE Price < 50
                    """).ToList();
                return data1;
                break;
            case 2:
                var data2 = db.Books.FromSqlRaw("""
                    SELECT * FROM Books
                    WHERE Price BETWEEN 50 AND 100
                    """).ToList();
                return data2;
                break;
            default:
                return null;
                break;
        }
    }
    // # 5
    static IEnumerable<dynamic> AuthorBookCount(ApplicationContext db)
    {
        var data = db.Set<AuthorInfoViewer>().FromSqlRaw("""
            SELECT Authors.Id as AuthorId, Authors.Name as AuthorName, Count(Books.AuthorId) as BooksCount FROM Authors
            JOIN Books on Books.AuthorId = Authors.Id
            GROUP BY Authors.Id, Authors.Name
            """).Select(e=>new {AuthorId = e.AuthorId, AuthorName = e.AuthorName, BooksCount = e.BooksCount}).ToList();
        return data;
    }

    static void Main(string[] args)
    {
        //using (ApplicationContext db = new ApplicationContext())
        //{
        //    db.Database.EnsureDeleted();
        //    db.Database.EnsureCreated();
        //    List<Category> categories = new List<Category>
        //    {
        //        new Category{Name = "Science"},
        //        new Category{Name = "Romance"},
        //        new Category{Name = "Mythology"},
        //        new Category{Name = "Supernatural"}
        //    };
        //    List<Author> authors = new List<Author>
        //    {
        //        new Author{Name = "Igor"},
        //        new Author{Name = "Mark"},
        //        new Author{Name = "Daisy"},
        //        new Author{Name = "Allen"},
        //        new Author{Name = "Mark the second"}
        //    };
        //    List<Book> books = new List<Book>
        //    {
        //        new Book{Name = "Example #1",DateOfRelease = new DateOnly(2006,10,10),Price = 10.00m, Author = authors[0], Category = categories[0]},
        //        new Book{Name = "Example #2",DateOfRelease = new DateOnly(2006,10,10),Price = 10.00m, Author = authors[2], Category = categories[3]},
        //        new Book{Name = "Example #3",DateOfRelease = new DateOnly(2006,10,10),Price = 10.00m, Author = authors[1], Category = categories[2]},
        //        new Book{Name = "Example #4",DateOfRelease = new DateOnly(2006,10,10),Price = 10.00m, Author = authors[1], Category = categories[1]},
        //        new Book{Name = "Example #5",DateOfRelease = new DateOnly(2006,10,10),Price = 10.00m, Author = authors[4], Category = categories[0]},
        //        new Book{Name = "Example #6",DateOfRelease = new DateOnly(2006,10,10),Price = 10.00m, Author = authors[3], Category = categories[1]},
        //        new Book{Name = "Example #7",DateOfRelease = new DateOnly(2006,10,10),Price = 10.00m, Author = authors[2], Category = categories[2]},
        //        new Book{Name = "Example #8",DateOfRelease = new DateOnly(2006,10,10),Price = 10.00m, Author = authors[4], Category = categories[3]},
        //        new Book{Name = "Example #9",DateOfRelease = new DateOnly(2006,10,10),Price = 10.00m, Author = authors[0], Category = categories[0]},
        //    };

        //    db.Categories.AddRange(categories);
        //    db.Authors.AddRange(authors);
        //    db.Books.AddRange(books);
        //    db.SaveChanges();
        //}
        using (ApplicationContext db = new ApplicationContext())
        {
            // # 1
            //var data = GetBookInfo(db);
            // # 2
            //DeleteLowestPricedBook(db, "Science");
            // # 3
            //UpdateBookPrice(db, "Science");
            // # 4
            //var data = ViewBooksCategorized(db, 1);
            // # 5
            //var data = AuthorBookCount(db);

        }
    }
}
public class AuthorInfoViewer
{
    public int AuthorId { get; set; }
    public string AuthorName { get; set; }
    public int BooksCount { get; set; }
}
public class BookInfoViewer
{
    public int Id { get; set; }
    public string BookName { get; set; }
    public string AuthorName { get; set; }
    public string CategoryName { get; set; }
    public decimal Price { get; set; }
    public DateOnly DateOfRelease { get; set; }
}
public class Book
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public DateOnly DateOfRelease { get; set; }

    //
    public int AuthorId { get; set; }
    public Author Author { get; set;}
    public int CategoryId { get; set; }
    public Category Category { get; set; }
}

public class Author
{
    public int Id { get; set; }
    public string Name { get; set; }

    //
    public List<Book> Books { get; set; }
}

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }

    //
    public List<Book> Books { get; set; }
}


public class ApplicationContext : DbContext
{
    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Author> Authors { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=Library;Trusted_Connection=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().HasOne(e => e.Author).WithMany(e => e.Books).HasForeignKey(e => e.AuthorId).HasPrincipalKey(e => e.Id);
        modelBuilder.Entity<Book>().HasOne(e => e.Category).WithMany(e => e.Books).HasForeignKey(e => e.CategoryId).HasPrincipalKey(e => e.Id);
        modelBuilder.Entity<BookInfoViewer>().HasNoKey().ToView(null);
        modelBuilder.Entity<AuthorInfoViewer>().HasNoKey().ToView(null);
    }
}