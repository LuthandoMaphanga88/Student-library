using Microsoft.EntityFrameworkCore;

public class StudentExchangeContext(DbContextOptions<StudentExchangeContext> options) : DbContext(options)
{
    public DbSet<StudentLibrary.Models.Message> Message { get; set; } = default!;
}
