static void EditBook()
{
    try
    {
        var id = ReadInt("Id книги: ", 1, int.MaxValue);
        using var db = new LibraryContext();
        var book = db.Books.FirstOrDefault(b => b.Id == id);
        if (book == null) { Console.WriteLine("Запись не найдена."); return; }

        Console.WriteLine($"Текущая цена: {book.Price}, доступна: {book.IsAvailable}");
        book.Price = ReadDecimal("Новая цена: ", 0, 1_000_000);
        book.IsAvailable = ReadBool("Доступна (y/n): ");
        db.SaveChanges();
        Console.WriteLine("Изменено.");
    }
    catch (Exception ex) { Console.WriteLine($"Ошибка БД: {ex.Message}"); }
}