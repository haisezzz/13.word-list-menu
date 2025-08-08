internal class Program
{
  static void Main(string[] args)
  {
    List<string> words = new List<string>();
    
    bool isRunning = true;

    while(isRunning)
    {
      Console.Clear();
      Console.WriteLine("What would you like to do?");
      Console.WriteLine("- - - - - - - - - - - - - -");
      Console.WriteLine("1. Add a word to the list.");
      Console.WriteLine("2. Remove a word from the list.");
      Console.WriteLine("3. Display the word list.");
      Console.WriteLine("4. Exit the program.");
      Console.WriteLine();
      string? choice = Console.ReadLine();
      Console.WriteLine();
      int.TryParse(choice, out int option);

      switch(choice)
      {
        case "1":
          addWord();
          break;
        case "2":
          removeWord();
          break;
        case "3":
          showList();
          break;
        case "4":
          Console.WriteLine("Exiting the program. Byebye! :)");
          isRunning = false;
          break;
      }
    }
    void addWord()
    {
      Console.Clear();
      Console.WriteLine("Please enter a word to add to the list:");
      Console.WriteLine();
      string? word = Console.ReadLine();
      words.Add(word!);
      Console.WriteLine();
      Console.WriteLine($"The word '{word}' has been added to the list!");
      Thread.Sleep(2000);
    }

    void removeWord()
    {
      Console.Clear();
      Console.WriteLine("Please enter a word to remove from the list:");
      Console.WriteLine();
      string? removingWord = Console.ReadLine();
      Console.WriteLine();
      if (words.Contains(removingWord!))
      {
        words.Remove(removingWord!);
        Console.WriteLine($"The word '{removingWord}' has been removed from the list!");
        Thread.Sleep(2000);
      }
      else
      {
        Console.WriteLine($"The word '{removingWord}' was not found in the list.");
        Thread.Sleep(2000);
      }
    }

    void showList()
    {
      Console.Clear();
      Console.WriteLine("Here is the current word list:");
      Console.WriteLine();
      foreach (string word in words)
      {
        Console.WriteLine($"- {word}");
      }
      Console.WriteLine();
      Console.WriteLine("Press any key to return to the menu.");
      Console.ReadKey();
    }
  }
}