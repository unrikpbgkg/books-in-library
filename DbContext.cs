public class LibraryContext : DbContext
{
    // Одна именованная константа строки подключения
    private const string ConnectionString = "Data Source=library.db";

    public DbSet<Book> Books { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite(ConnectionString);
}