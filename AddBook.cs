static void AddBook()
{
    try
    {
        var title  = ReadNonEmpty("Название: ");
        var author = ReadNonEmpty("Автор: ");
        var isbn   = ReadNonEmpty("ISBN: ");
        var pages  = ReadInt("Страниц: ", 1, 100000);
        var price  = ReadDecimal("Цена: ", 0, 1_000_000);
        var avail  = ReadBool("Доступна (y/n): ");

        using var db = new LibraryContext();

        if (db.Books.Any(b => b.Isbn == isbn))
        {
            Console.WriteLine("Книга с таким ISBN уже есть.");
            return;
        }

        db.Books.Add(new Book
        {
            Title = title, Author = author, Isbn = isbn,
            Pages = pages, Price = price,
            AddedAt = DateTime.Now, IsAvailable = avail
        });
        db.SaveChanges();
        Console.WriteLine("Книга добавлена.");
    }
    catch (Exception ex) { Console.WriteLine($"Ошибка БД: {ex.Message}"); }
}