static void DeleteBook()
{
    try
    {
        var id = ReadInt("Id книги: ", 1, int.MaxValue);
        using var db = new LibraryContext();
        var book = db.Books.FirstOrDefault(b => b.Id == id);
        if (book == null) { Console.WriteLine("Запись не найдена."); return; }

        Console.Write($"Удалить «{book.Title}»? (y/n): ");
        if (Console.ReadLine()?.Trim().ToLower() != "y") { Console.WriteLine("Отменено."); return; }

        db.Books.Remove(book);
        db.SaveChanges();
        Console.WriteLine("Удалено.");
    }
    catch (Exception ex) { Console.WriteLine($"Ошибка БД: {ex.Message}"); }
}