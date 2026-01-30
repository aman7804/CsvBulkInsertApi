using CsvBulkInsertApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CsvBulkInsertApi
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Person> Persons { get; set; }
    }
}
