using var db = new LibraryContext();
db.Database.EnsureCreated();   // один раз при запуске, не удаляет данные