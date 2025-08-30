using System.Collections.Concurrent;

class Program
{
  static async Task Main()
  {
    Console.Write("Введи путь к каталогу: ");
    string directoryPath = Console.ReadLine();
    
    if (!Directory.Exists(directoryPath))
    {
      Console.WriteLine("Указанный каталог не найден.");
      return;
    }

    Console.Write("Введи слово для поиска: ");
    string searchWord = Console.ReadLine();

    string[] files = Directory.GetFiles(directoryPath, "*.*", SearchOption.AllDirectories);
    
    ConcurrentBag<string> results = new ConcurrentBag<string>();
    
    var tasks = files.Select(file => Task.Run(() =>
    {
      try
      {
        string content = File.ReadAllText(file);

        if (content.Contains(searchWord, StringComparison.OrdinalIgnoreCase))
        {
          results.Add(file);
        }
      }
      catch (Exception ex)
      {
        Console.WriteLine($"Ошибка при обработке файла {file}: {ex.Message}");
      }
    }));
    
    await Task.WhenAll(tasks);
    
    Console.WriteLine($"Слово ({searchWord}) найдено в {results.Count} файлах:");
    foreach (var result in results)
    {
      Console.WriteLine(result);
    }
  }
}