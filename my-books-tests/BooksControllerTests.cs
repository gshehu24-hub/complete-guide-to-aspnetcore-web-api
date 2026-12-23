using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using my_books.Controllers;
using my_books.Data;
using my_books.Data.Models;
using my_books.Data.Services;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace my_books_tests
{
    public class BooksControllerTests
    {
        [TestCase(null, new int[] { 1, 2, 3 })]
        [TestCase(true, new int[] { 1, 3 })]
        [TestCase(false, new int[] { 2 })]
        public void GetAllBooks_FiltersByReadStatus(bool? isRead, int[] expectedBookIds)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "BooksReadStatusTest")
                .Options;

            using var context = new AppDbContext(options);
            context.Database.EnsureDeleted();
            context.Books.AddRange(
                new Book { Id = 1, Title = "Read book", IsRead = true },
                new Book { Id = 2, Title = "Unread book", IsRead = false },
                new Book { Id = 3, Title = "Another read book", IsRead = true });
            context.SaveChanges();

            var controller = new BooksController(new BooksService(context));
            var result = controller.GetAllBooks(isRead);

            Assert.That(result, Is.TypeOf<OkObjectResult>());
            var books = (List<Book>)((OkObjectResult)result).Value;
            Assert.That(books.Select(book => book.Id), Is.EquivalentTo(expectedBookIds));
        }
    }
}
