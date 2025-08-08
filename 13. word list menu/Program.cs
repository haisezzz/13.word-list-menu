internal class Program
{
  static void Main(string[] args)
  {
    List<string> words = new List<string>();
    
    bool isRunning = true;

    while(isRunning)
    {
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
    }

    void removeWord()
    {
    }

    void showList()
    {
    }
  }
}