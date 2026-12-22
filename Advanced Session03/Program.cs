
using System;

class Program
{
    static void Main(string[] args)
    {
        // Exercise 1

        List<int> grades = new List<int>()
        { 85, 92, 78, 95, 88, 70, 100, 65 };

        
        Console.WriteLine("Grades:");
        foreach (int grade in grades)
        {
            Console.WriteLine(grade);
        }

        
        Console.WriteLine("Count: " + grades.Count);
        Console.WriteLine("First: " + grades.First());
        Console.WriteLine("Last: " + grades.Last());

        
        grades.Sort();
        Console.WriteLine("Sorted Grades:");
        Console.WriteLine(string.Join(", ", grades));

        
        Console.WriteLine("First above 90: " +
            grades.First(x => x > 90));

        
        Console.WriteLine("Failing Grades:");
        foreach (int grade in grades)
        {
            if (grade < 75)
            {
                Console.WriteLine(grade);
            }
        }

        
        grades.RemoveAll(x => x < 75);
        Console.WriteLine("After Remove:");
        Console.WriteLine(string.Join(", ", grades));

        
        Console.WriteLine("Contains 100: " +
            grades.Contains(100));

        // Convert grades to List<string>
        List<string> gradeMessages = new List<string>();

        foreach (int grade in grades)
        {
            gradeMessages.Add("Grade: " + grade);
        }

        foreach (string item in gradeMessages)
        {
            Console.WriteLine(item);
        }


        // Exercise 2

        SortedDictionary<int, string> players =
            new SortedDictionary<int, string>();

        players.Add(500, "Ahmed");
        players.Add(200, "Sara");
        players.Add(800, "Ali");
        players.Add(350, "Mona");

        Console.WriteLine("\nLeaderboard:");

        foreach (var player in players)
        {
            Console.WriteLine(player.Key + " = " + player.Value);
        }

        foreach (var player in players)
        {
            Console.WriteLine("First Key: " + player.Key);
            Console.WriteLine("First Value: " + player.Value);
            break;
        }

        Console.WriteLine("Score 500 exists: " +
            players.ContainsKey(500));

        if (players.TryGetValue(999, out string name))
        {
            Console.WriteLine(name);
        }
        else
        {
            Console.WriteLine("Player not found");
        }

        // Remove score 200
        players.Remove(200);

        Console.WriteLine("After Remove:");

        foreach (var player in players)
        {
            Console.WriteLine(player.Key + " = " + player.Value);
        }


        //  Exercise 3

        Dictionary<string, string> contacts =
            new Dictionary<string, string>();

        contacts.Add("Ahmed", "01011111111");
        contacts.Add("Sara", "01022222222");
        contacts.Add("Ali", "01033333333");
        contacts.Add("Mona", "01044444444");

        contacts["Omar"] = "01055555555";

        try
        {
            contacts.Add("Ahmed", "01099999999");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }

        bool result = contacts.TryAdd("Ahmed", "01088888888");
        Console.WriteLine("TryAdd: " + result);

        Console.WriteLine("Ahmed exists: " +
            contacts.ContainsKey("Ahmed"));

        Console.WriteLine("John exists: " +
            contacts.ContainsKey("John"));

        // Get contact with fallback
        string phone;

        if (contacts.TryGetValue("John", out phone))
        {
            Console.WriteLine(phone);
        }
        else
        {
            Console.WriteLine("Not Found");
        }


        Console.WriteLine("Names:");
        Console.WriteLine(string.Join(", ", contacts.Keys));

        Console.WriteLine("Phone Numbers:");
        Console.WriteLine(string.Join(", ", contacts.Values));


        //  Exercise 4 

        HashSet<string> emails =
            new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

        
        emails.Add("ahmed@test.com");
        emails.Add("AHMED@test.com");
        emails.Add("sara@test.com");
        emails.Add("Sara@Test.Com");

        Console.WriteLine("Email Count: " + emails.Count);

        HashSet<int> setA =
            new HashSet<int>() { 1, 2, 3, 4, 5 };

        HashSet<int> setB =
            new HashSet<int>() { 4, 5, 6, 7, 8 };

        HashSet<int> union = new HashSet<int>(setA);
        union.UnionWith(setB);

        Console.WriteLine("Union:");
        Console.WriteLine(string.Join(", ", union));

        HashSet<int> intersection = new HashSet<int>(setA);
        intersection.IntersectWith(setB);

        Console.WriteLine("Intersection:");
        Console.WriteLine(string.Join(", ", intersection));

        HashSet<int> difference = new HashSet<int>(setA);
        difference.ExceptWith(setB);

        Console.WriteLine("Difference:");
        Console.WriteLine(string.Join(", ", difference));

        HashSet<int> smallSet =
            new HashSet<int>() { 1, 2 };

        Console.WriteLine("Is Subset: " +
            smallSet.IsSubsetOf(setA));


        //  Exercise 5 

        Queue<string> documents = new Queue<string>();

        documents.Enqueue("Report.pdf");
        documents.Enqueue("Invoice.pdf");
        documents.Enqueue("Letter.docx");
        documents.Enqueue("Resume.pdf");
        documents.Enqueue("Photo.jpg");

        Console.WriteLine("Documents:");

        foreach (string doc in documents)
        {
            Console.WriteLine(doc);
        }

        Console.WriteLine("Count: " + documents.Count);

        Console.WriteLine("Next Document: " +
            documents.Peek());

        while (documents.Count > 0)
        {
            string doc = documents.Dequeue();
            Console.WriteLine("Printing: " + doc);
        }

        if (documents.TryDequeue(out string document))
        {
            Console.WriteLine(document);
        }
        else
        {
            Console.WriteLine("Queue is Empty");
        }


        // Exercise 6

        Stack<string> history = new Stack<string>();

        history.Push("google.com");
        history.Push("github.com");
        history.Push("stackoverflow.com");
        history.Push("youtube.com");
        history.Push("claude.ai");

        Console.WriteLine("Current Page: " + history.Peek());

        for (int i = 0; i < 3; i++)
        {
            string page = history.Pop();
            Console.WriteLine("Leaving: " + page);
        }

        Console.WriteLine("Current Page: " + history.Peek());

        while (history.Count > 0)
        {
            history.Pop();
        }

        if (history.TryPop(out string pageName))
        {
            Console.WriteLine(pageName);
        }
        else
        {
            Console.WriteLine("Stack is Empty");
        }
    }
}
