using System.Text.Json;

namespace DictionaryApp
{
    public class Word
    {
        public string Text { get; set; }
        public List<string> Translations { get; set; }
        public Word()
        {
            Translations = new List<string>();
        }
    }
    public class Program
    {
        static string path = "dictionary.json";
        static List<Word> LoadDictionary()
        {
            if (!File.Exists(path))
            {
                return new List<Word>();
            }
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<Word>>(json);
        }
        static void SaveDictionary(List<Word> words)
        {
            string json = JsonSerializer.Serialize(words);
            File.WriteAllText(path, json);
        }
        static void AddWord()
        {
            var words = LoadDictionary();
            Console.Write("Enter word: ");
            string wordText = Console.ReadLine();
            Word word = new Word();
            word.Text = wordText;
            Console.Write("Enter translation: ");
            string tr = Console.ReadLine();
            word.Translations.Add(tr);
            words.Add(word);
            SaveDictionary(words);
        }
        static void AddTranslation()
        {
            var words = LoadDictionary();
            Console.Write("Word: ");
            string wordText = Console.ReadLine();
            for (int i = 0; i < words.Count; i++)
            {
                if (words[i].Text == wordText)
                {
                    Console.Write("New translation: ");
                    string tr = Console.ReadLine();
                    words[i].Translations.Add(tr);
                }
            } SaveDictionary(words);
        }
        static void FindWord()
        {
            var words = LoadDictionary();
            Console.Write("Enter word: ");
            string wordText = Console.ReadLine();
            for (int i = 0; i < words.Count; i++)
            {
                if (words[i].Text == wordText)
                {
                    Console.WriteLine("Translations:");
                    for (int j = 0; j < words[i].Translations.Count; j++)
                    {
                        Console.WriteLine(words[i].Translations[j]);
                    }
                }
            }
        }
        static void DeleteWord()
        {
            var words = LoadDictionary();
            Console.Write("Enter word: ");
            string wordText = Console.ReadLine();
            for (int i = 0; i < words.Count; i++)
            {
                if (words[i].Text == wordText)
                {
                    words.RemoveAt(i);
                }
            } SaveDictionary(words);
        }

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1 Add word");
                Console.WriteLine("2 Add translation");
                Console.WriteLine("3 Find word");
                Console.WriteLine("4 Delete word");
                Console.WriteLine("0 Exit");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddWord();
                        break;
                    case "2":
                        AddTranslation();
                        break;
                    case "3":
                        FindWord();
                        break;
                    case "4":
                        DeleteWord();
                        break;
                    case "0":
                        return;
                }
                Console.WriteLine("Press key ...");
                Console.ReadKey();
            }
        }
    }
}