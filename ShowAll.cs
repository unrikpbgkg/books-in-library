static void ShowAll()
{
    try
    {
        using var db = new LibraryContext();
        var books = db.Books
            .OrderBy(b => b.Author)
            .ThenBy(b => b.Title)
            .ToList();

        if (books.Count == 0) { Console.WriteLine("Список пуст."); return; }

        Console.WriteLine($"{"Id",-4} {"Название",-30} {"Автор",-20} {"ISBN",-15} {"Стр",5} {"Цена",8} {"Добавлена",-12} {"Доступна",-8}");
        foreach (var b in books)
            Console.WriteLine($"{b.Id,-4} {b.Title,-30} {b.Author,-20} {b.Isbn,-15} {b.Pages,5} {b.Price,8:F2} {b.AddedAt:dd.MM.yyyy} {(b.IsAvailable ? "да" : "нет"),-8}");
    }
    catch (Exception ex) { Console.WriteLine($"Ошибка БД: {ex.Message}"); }
}