namespace collections
{
    internal class Program
    {
        static void Main(string[] args)
        {

         
            //Students grade
            List<int> Grades = [85, 92, 78, 95, 88, 70, 100, 65];

            Console.WriteLine($"first grade:{Grades[0]}");
            Console.WriteLine($"Last grade:{Grades[Grades.Count - 1]}");
            Console.WriteLine($"Counts:{Grades.Count}");

            foreach (var grade in Grades)
                Console.WriteLine(grade);

            Console.WriteLine("=========================");
            Console.WriteLine("SORT");
            Console.WriteLine("=========================");

            Grades.Sort();

            foreach (var grade in Grades)
                Console.WriteLine(grade);

            Console.WriteLine("=========================");
            Console.WriteLine("ABOVE 90");
            Console.WriteLine("=========================");

            int FA90 = Grades.Find(n => n > 90);
            Console.WriteLine(FA90);

            Console.WriteLine("=========================");
            Console.WriteLine("BELOW 75");
            Console.WriteLine("=========================");

            foreach (var grade in Grades)
                if (grade < 75)
                    Console.WriteLine(grade);

            Console.WriteLine("=========================");
            Console.WriteLine("CONTAINS 100?");
            Console.WriteLine("=========================");

            Console.WriteLine(Grades.Contains(100));

            Console.WriteLine("=========================");
            Console.WriteLine("REMOVE ALL FAILING GRADES");
            Console.WriteLine("=========================");

            Grades.RemoveAll(n => n < 75);

            foreach (var grade in Grades)
                Console.WriteLine(grade);

            Console.WriteLine("=========================");
            Console.WriteLine("GRADE STRINGS");
            Console.WriteLine("=========================");

            List<string> GradeText = [];

            foreach (var grade in Grades)
                GradeText.Add($"Grade: {grade}");

            foreach (var text in GradeText)
                Console.WriteLine(text);


            // LEADERBOARD

            Console.WriteLine("\n=========================");
            Console.WriteLine("LEADERBOARD");
            Console.WriteLine("=========================");

            SortedList<int, string> Leaderboard = new SortedList<int, string>();

            Leaderboard.Add(500, "Ahmed");
            Leaderboard.Add(200, "Sara");
            Leaderboard.Add(800, "Ali");
            Leaderboard.Add(350, "Mona");

            Console.WriteLine("ALL PLAYERS");
            Console.WriteLine("=========================");

            foreach (var player in Leaderboard)
                Console.WriteLine($"{player.Key} = {player.Value}");

            Console.WriteLine("=========================");
            Console.WriteLine("FIRST KEY AND VALUE");
            Console.WriteLine("=========================");

            Console.WriteLine($"First Key: {Leaderboard.Keys[0]}");
            Console.WriteLine($"First Value: {Leaderboard.Values[0]}");

            Console.WriteLine("=========================");
            Console.WriteLine("CONTAINS SCORE 500?");
            Console.WriteLine("=========================");

            Console.WriteLine(Leaderboard.ContainsKey(500));

            Console.WriteLine("=========================");
            Console.WriteLine("SEARCH FOR SCORE 999");
            Console.WriteLine("=========================");

            if (Leaderboard.TryGetValue(999, out var Player999))
                Console.WriteLine(Player999);
            else
                Console.WriteLine("Player Not Found");

            Console.WriteLine("=========================");
            Console.WriteLine("REMOVE SCORE 200");
            Console.WriteLine("=========================");

            Leaderboard.Remove(200);

            foreach (var player in Leaderboard)
                Console.WriteLine($"{player.Key} = {player.Value}");


            //PHONE BOOK

            Console.WriteLine("\n=========================");
            Console.WriteLine("PHONE BOOK");
            Console.WriteLine("=========================");

            Dictionary<string, string> PhoneBook = new Dictionary<string, string>();

            PhoneBook.Add("Ahmed", "01011111111");
            PhoneBook.Add("Sara", "01022222222");
            PhoneBook.Add("Ali", "01033333333");
            PhoneBook.Add("Mona", "01044444444");

            Console.WriteLine("=========================");
            Console.WriteLine("ADD CONTACT USING []");
            Console.WriteLine("=========================");

            PhoneBook["Nour"] = "01055555555";

            foreach (var contact in PhoneBook)
                Console.WriteLine($"{contact.Key} = {contact.Value}");

            Console.WriteLine("=========================");
            Console.WriteLine("ADD DUPLICATE USING ADD");
            Console.WriteLine("=========================");

            try
            {
                PhoneBook.Add("Ahmed", "01111111111");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("=========================");
            Console.WriteLine("ADD DUPLICATE USING TRYADD");
            Console.WriteLine("=========================");

            bool Added = PhoneBook.TryAdd("Sara", "01222222222");
            Console.WriteLine(Added);

            Console.WriteLine("=========================");
            Console.WriteLine("SEARCH FOR CONTACT");
            Console.WriteLine("=========================");

            Console.WriteLine(PhoneBook.ContainsKey("Omar"));

            Console.WriteLine("=========================");
            Console.WriteLine("GET CONTACT WITH FALLBACK");
            Console.WriteLine("=========================");

            if (PhoneBook.TryGetValue("Omar", out var ContactNumber))
                Console.WriteLine(ContactNumber);
            else
                Console.WriteLine("Not Found");

            Console.WriteLine("=========================");
            Console.WriteLine("ALL KEYS");
            Console.WriteLine("=========================");

            Console.WriteLine(string.Join(", ", PhoneBook.Keys));

            Console.WriteLine("=========================");
            Console.WriteLine("ALL VALUES");
            Console.WriteLine("=========================");

            Console.WriteLine(string.Join(", ", PhoneBook.Values));


            //UNIQUE EMAIL VALIDATOR

            Console.WriteLine("\n=========================");
            Console.WriteLine("UNIQUE EMAIL VALIDATOR");
            Console.WriteLine("=========================");

            HashSet<string> Emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            Emails.Add("ahmed@test.com");
            Emails.Add("AHMED@test.com");
            Emails.Add("sara@test.com");
            Emails.Add("Sara@Test.Com");

            Console.WriteLine("=========================");
            Console.WriteLine("EMAIL COUNT");
            Console.WriteLine("=========================");

            Console.WriteLine(Emails.Count);
            Console.WriteLine("Only 2 emails are stored because HashSet ignores letter case.");

            foreach (var email in Emails)
                Console.WriteLine(email);

            Console.WriteLine("=========================");
            Console.WriteLine("SET OPERATIONS");
            Console.WriteLine("=========================");

            HashSet<int> SetA = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> SetB = new HashSet<int> { 4, 5, 6, 7, 8 };

            Console.WriteLine("=========================");
            Console.WriteLine("UNION");
            Console.WriteLine("=========================");

            HashSet<int> UnionSet = new HashSet<int>(SetA);
            UnionSet.UnionWith(SetB);

            foreach (var number in UnionSet)
                Console.WriteLine(number);

            Console.WriteLine("=========================");
            Console.WriteLine("INTERSECTION");
            Console.WriteLine("=========================");

            HashSet<int> IntersectSet = new HashSet<int>(SetA);
            IntersectSet.IntersectWith(SetB);

            foreach (var number in IntersectSet)
                Console.WriteLine(number);

            Console.WriteLine("=========================");
            Console.WriteLine("EXCEPT");
            Console.WriteLine("=========================");

            HashSet<int> ExceptSet = new HashSet<int>(SetA);
            ExceptSet.ExceptWith(SetB);

            foreach (var number in ExceptSet)
                Console.WriteLine(number);

            Console.WriteLine("=========================");
            Console.WriteLine("IS SUBSET OF?");
            Console.WriteLine("=========================");

            HashSet<int> CheckSet = new HashSet<int> { 1, 2 };

            Console.WriteLine(CheckSet.IsSubsetOf(SetA));


            // PRINT QUEUE SIMULATOR

            Console.WriteLine("\n=========================");
            Console.WriteLine("PRINT QUEUE SIMULATOR");
            Console.WriteLine("=========================");

            Queue<string> Documents = new Queue<string>();

            Documents.Enqueue("Report.pdf");
            Documents.Enqueue("Invoice.pdf");
            Documents.Enqueue("Letter.docx");
            Documents.Enqueue("Resume.pdf");
            Documents.Enqueue("Photo.jpg");

            Console.WriteLine("=========================");
            Console.WriteLine("QUEUE CONTENTS");
            Console.WriteLine("=========================");

            foreach (var document in Documents)
                Console.WriteLine(document);

            Console.WriteLine($"Count: {Documents.Count}");

            Console.WriteLine("=========================");
            Console.WriteLine("NEXT DOCUMENT");
            Console.WriteLine("=========================");

            Console.WriteLine(Documents.Peek());

            Console.WriteLine("=========================");
            Console.WriteLine("PRINT DOCUMENTS");
            Console.WriteLine("=========================");

            while (Documents.Count > 0)
            {
                string document = Documents.Dequeue();
                Console.WriteLine($"Printing: {document}");
            }

            Console.WriteLine("=========================");
            Console.WriteLine("TRY DEQUEUE");
            Console.WriteLine("=========================");

            if (Documents.TryDequeue(out var NextDocument))
                Console.WriteLine(NextDocument);
            else
                Console.WriteLine("Queue is empty");


            // BROWSER HISTORY

            Console.WriteLine("\n=========================");
            Console.WriteLine("BROWSER HISTORY");
            Console.WriteLine("=========================");

            Stack<string> History = new Stack<string>();

            History.Push("google.com");
            History.Push("github.com");
            History.Push("stackoverflow.com");
            History.Push("youtube.com");
            History.Push("claude.ai");

            Console.WriteLine("=========================");
            Console.WriteLine("CURRENT PAGE");
            Console.WriteLine("=========================");

            Console.WriteLine(History.Peek());

            Console.WriteLine("=========================");
            Console.WriteLine("GO BACK 3 TIMES");
            Console.WriteLine("=========================");

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Leaving: {History.Pop()}");
            }

            Console.WriteLine("=========================");
            Console.WriteLine("CURRENT PAGE AFTER BACK");
            Console.WriteLine("=========================");

            Console.WriteLine(History.Peek());

            Console.WriteLine("=========================");
            Console.WriteLine("TRY POP ON EMPTY STACK");
            Console.WriteLine("=========================");

            History.Clear();

            if (History.TryPop(out var LastPage))
                Console.WriteLine(LastPage);
            else
                Console.WriteLine("Stack is empty");



        }
    }
}
 