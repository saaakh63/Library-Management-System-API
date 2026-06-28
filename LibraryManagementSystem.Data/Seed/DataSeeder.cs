using LibraryManagementSystem.Data.Models;
using Microsoft.AspNetCore.Identity;

namespace LibraryManagementSystem.Data.Seed
{
    public static class DataSeeder
    {
        public static void SeedData(AppDbContext context)
        {
            if (context.Users.Any())
                return;

            var passwordHasher = new PasswordHasher<User>();

            var adminUser = new User
            {
                Username = "admin",
                Role = "Admin",
                Email = "admin@library.com",
                FullName = "System Administrator",
                CreatedAt = DateTime.Now,
                IsActive = true
            };
            adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "Admin@123");

            var librarianUser = new User
            {
                Username = "librarian1",
                Role = "Librarian",
                Email = "librarian@library.com",
                FullName = "Sara Ahmed",
                CreatedAt = DateTime.Now,
                IsActive = true
            };
            librarianUser.PasswordHash = passwordHasher.HashPassword(librarianUser, "Librarian@123");

            var staffUser = new User
            {
                Username = "staff1",
                Role = "Staff",
                Email = "staff@library.com",
                FullName = "Mohamed Ali",
                CreatedAt = DateTime.Now,
                IsActive = true
            };
            staffUser.PasswordHash = passwordHasher.HashPassword(staffUser, "Staff@123");

            context.Users.AddRange(adminUser, librarianUser, staffUser);
            context.SaveChanges();

            var publisher1 = new Publisher { Name = "Pearson Education", Email = "info@pearson.com", Address = "London, UK" };
            var publisher2 = new Publisher { Name = "O'Reilly Media", Email = "info@oreilly.com", Address = "California, USA" };
            var publisher3 = new Publisher { Name = "Manning Publications", Email = "info@manning.com", Address = "New York, USA" };

            context.Publishers.AddRange(publisher1, publisher2, publisher3);
            context.SaveChanges();

            var programmingCat = new Category { Name = "Programming", Description = "Programming and software development books" };
            var scienceCat = new Category { Name = "Science", Description = "Science books" };
            var fictionCat = new Category { Name = "Fiction", Description = "Fiction and novels" };

            context.Categories.AddRange(programmingCat, scienceCat, fictionCat);
            context.SaveChanges();

            var webDevCat = new Category { Name = "Web Development", Description = "Web development books", ParentCategoryId = programmingCat.Id };
            var dbCat = new Category { Name = "Database", Description = "Database and SQL books", ParentCategoryId = programmingCat.Id };

            context.Categories.AddRange(webDevCat, dbCat);
            context.SaveChanges();

            var author1 = new Author { FirstName = "Robert", LastName = "Martin", Bio = "Author of Clean Code", Nationality = "American" };
            var author2 = new Author { FirstName = "Martin", LastName = "Fowler", Bio = "Author of Refactoring", Nationality = "British" };
            var author3 = new Author { FirstName = "Jon", LastName = "Skeet", Bio = "C# in Depth author", Nationality = "British" };
            var author4 = new Author { FirstName = "Andrew", LastName = "Troelsen", Bio = ".NET expert", Nationality = "American" };

            context.Authors.AddRange(author1, author2, author3, author4);
            context.SaveChanges();

            var book1 = new Book
            {
                Title = "Clean Code: A Handbook of Agile Software Craftsmanship",
                ISBN = "978-0132350884",
                Edition = "1st Edition",
                Language = "English",
                PublicationYear = 2008,
                Summary = "A guide to writing clean and maintainable code.",
                Status = BookStatus.In,
                PublisherId = publisher1.Id,
                CategoryId = programmingCat.Id
            };

            var book2 = new Book
            {
                Title = "C# in Depth",
                ISBN = "978-1617294532",
                Edition = "4th Edition",
                Language = "English",
                PublicationYear = 2019,
                Summary = "A deep dive into the C# programming language.",
                Status = BookStatus.In,
                PublisherId = publisher2.Id,
                CategoryId = programmingCat.Id
            };

            var book3 = new Book
            {
                Title = "ASP.NET Core in Action",
                ISBN = "978-1617298301",
                Edition = "2nd Edition",
                Language = "English",
                PublicationYear = 2021,
                Summary = "Build web apps and APIs with ASP.NET Core.",
                Status = BookStatus.Out,
                PublisherId = publisher2.Id,
                CategoryId = webDevCat.Id
            };

            var book4 = new Book
            {
                Title = "Entity Framework Core in Action",
                ISBN = "978-1617298363",
                Edition = "2nd Edition",
                Language = "English",
                PublicationYear = 2021,
                Summary = "Learn how to use Entity Framework Core effectively.",
                Status = BookStatus.In,
                PublisherId = publisher3.Id,
                CategoryId = dbCat.Id
            };

            context.Books.AddRange(book1, book2, book3, book4);
            context.SaveChanges();

            context.BookAuthors.AddRange(
                new BookAuthor { BookId = book1.Id, AuthorId = author1.Id },
                new BookAuthor { BookId = book2.Id, AuthorId = author3.Id },
                new BookAuthor { BookId = book3.Id, AuthorId = author2.Id },
                new BookAuthor { BookId = book4.Id, AuthorId = author4.Id },
                new BookAuthor { BookId = book3.Id, AuthorId = author3.Id }
            );
            context.SaveChanges();

            var member1 = new Member
            {
                FirstName = "Ahmed",
                LastName = "Hassan",
                Email = "ahmed.hassan@email.com",
                Phone = "01012345678",
                Address = "Cairo, Egypt",
                MembershipDate = DateTime.Now.AddMonths(-6),
                IsActive = true
            };

            var member2 = new Member
            {
                FirstName = "Nour",
                LastName = "Ibrahim",
                Email = "nour.ibrahim@email.com",
                Phone = "01098765432",
                Address = "Alexandria, Egypt",
                MembershipDate = DateTime.Now.AddMonths(-3),
                IsActive = true
            };

            context.Members.AddRange(member1, member2);
            context.SaveChanges();

            var borrow1 = new BorrowTransaction
            {
                BookId = book3.Id,
                MemberId = member1.Id,
                BorrowDate = DateTime.Now.AddDays(-7),
                DueDate = DateTime.Now.AddDays(7),
                IsReturned = false,
                Notes = "Regular borrow"
            };

            var borrow2 = new BorrowTransaction
            {
                BookId = book1.Id,
                MemberId = member2.Id,
                BorrowDate = DateTime.Now.AddDays(-20),
                DueDate = DateTime.Now.AddDays(-6),
                ReturnDate = DateTime.Now.AddDays(-8),
                IsReturned = true,
                Notes = "Returned on time"
            };

            context.BorrowTransactions.AddRange(borrow1, borrow2);
            context.SaveChanges();
        }
    }
}
