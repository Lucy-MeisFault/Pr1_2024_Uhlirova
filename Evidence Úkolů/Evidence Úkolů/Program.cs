using System.ComponentModel.Design;
using System.Threading.Tasks;

namespace Evidence_Úkolů
{
    internal class Program
    {
        static List<User> users = new List<User>();
        static User loggedUser = null;

        static void Main(string[] args)
        {
            Load();
            bool exit = false;

            // nechce se mi znovu a znovu zadavat data pro testovani
            User pepa = new User("pepa", "1234");
            pepa.Tasks.Add(new Task("Uklidit pokoj", 3, "Ukliď celý pokoj, včetně podlahy", null));
            pepa.Tasks.Add(new Task("Napsat domácí úkol", 5, "Matematika, kapitola 4, strana 57", null));

            User lucie = new User("lucie", "abcd");
            lucie.Tasks.Add(new Task("Zalít kytky", 2, "Zalít všechny květiny v obýváku", null));
            users.Add(pepa);
            users.Add(lucie);


            users.Add(pepa);
            users.Add(lucie);

            while (!exit)
            {
                int choice = 0; //menu pred prihlasenim
                bool userExit = false;
                Console.WriteLine("menu prihlaseni");
                Console.WriteLine("---------------");
                Console.WriteLine("1: prihlasit se");
                Console.WriteLine("2: vypnout");
                Console.WriteLine("3: zaregistrovat");
                do { choice = ReadInt(); } while (choice < 1 || choice > 3);

                Console.Clear();
                switch (choice)
                {
                    case 1: loggedUser = Login(); break;
                    case 2:
                        exit = true;
                        Save();
                        continue;
                    case 3: Register(); continue;
                }

                if (loggedUser != null)
                {
                    choice = 0;
                    while (!userExit)
                    {
                        Console.WriteLine("(ok)");
                        Console.ReadKey();
                        Console.Clear();

                        Console.WriteLine("     MENU  " + loggedUser); //menu po prihlaseni
                        Console.WriteLine("----------------");
                        Console.WriteLine();
                        Console.WriteLine("1) Přidat úkol");
                        Console.WriteLine();
                        Console.WriteLine("2) Vypsat úkoly");
                        Console.WriteLine();
                        Console.WriteLine("3) Smazat úkol");
                        Console.WriteLine();
                        Console.WriteLine("4) Odhlásit se");
                        Console.WriteLine();
                        Console.WriteLine("5) Označit úkol jako hotový");
                        Console.WriteLine();
                        Console.WriteLine("6: vyhledat ukol");

                        do { choice = ReadInt(); } while (choice < 1 || choice > 6);

                        Console.Clear();

                        switch (choice)
                        {
                            case 1:
                                Console.WriteLine("1) Přidat úkol");
                                AddTask(loggedUser);
                                break;

                            case 2:
                                Console.WriteLine("2) Vypsat úkoly");
                                ListTasks(loggedUser);
                                break;

                            case 3:
                                Console.WriteLine("3) Smazat úkol");
                                RemoveTask(loggedUser);
                                break;

                            case 4:
                                Console.WriteLine("4) Odhlásit se");
                                userExit = true;
                                loggedUser = null;
                                break;

                            case 5:
                                Console.WriteLine("5) Označit úkol jako hotový");
                                MarkDone(loggedUser);
                                break;
                            case 6:
                                Console.WriteLine("vyhledat ukol.");
                                LookForTask(loggedUser);
                                break;
                        }
                    }
                }
            }
        }

        public static int ReadInt() //bezpecne nacteni intu
        {
            int number;
            while (!int.TryParse(Console.ReadLine(), out number)) 
            {
                Console.WriteLine("zadejte cislo");
            }
            return number;
        }

        public static string ReadString() //bezpecne nacteni stringu
        {
            string input = Console.ReadLine();
            while (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("zadejte znovu");
                input = Console.ReadLine();
            }
            return input;
        }

        public static int SelectFromList<T>(List<T> list) //da uzivateli na vyber z listu
        {
            Console.WriteLine("Vyber z možností:");
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"{i + 1}: {list[i]}");
            }

            int choice;
            do
            {
                choice = ReadInt();
            } while (choice < 1 || choice > list.Count);

            return choice - 1;
        }

        public static void AddTask(User loggedUser)
        {
            Console.WriteLine("zadejte nazev");
            string name = ReadString();
            Console.WriteLine("zadejte prioritu 1-5 (5 je nejvice)");
            int priority = 0;
            do { priority = ReadInt(); } while (priority < 1 || priority > 5);

            Console.WriteLine("zadejte popis");
            string description = ReadString();

            loggedUser.Tasks.Add(new Task(name, priority, description, null));
        }

        public static void RemoveTask(User loggedUser)
        {
            Console.WriteLine("Vyberte jaky ukol odstranit");
            int index = SelectFromList(loggedUser.Tasks);
            loggedUser.Tasks.RemoveAt(index);
        }

        public static void DisplayWithPriority(int priority, string text)
        {
            switch (priority)
            {
                case 0: Console.ForegroundColor = ConsoleColor.Blue; break;
                case 1: Console.ForegroundColor = ConsoleColor.Green; break;
                case 2: Console.ForegroundColor = ConsoleColor.Yellow; break;
                case 3: Console.ForegroundColor = ConsoleColor.DarkYellow; break;
                case 4: Console.ForegroundColor = ConsoleColor.Magenta; break;
                case 5: Console.ForegroundColor = ConsoleColor.Red; break;
            }

            Console.WriteLine(text);
            Console.ResetColor();
        }

        public static void ListTasks(User loggedUser) //vypise ukoly a da uzivateli moznost se podivat na popis
        {
            var sortedTasks = loggedUser.Tasks.OrderByDescending(t => t.Importance).ToList();

            foreach (var task in sortedTasks)
            {
                DisplayWithPriority(task.Importance, task.Name);
            }
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("0: zavřít");
            Console.WriteLine("1: popis úkolu");

            int input = ReadInt();

            if (input == 1)
            {
                Console.Clear();
                int i = 1;
                foreach (var task in sortedTasks)
                {
                    Console.WriteLine($"{i}: {task.Name}");
                    i++;
                }

                Console.WriteLine("Zadejte číslo úkolu pro zobrazení popisu:");
                int taskNumber;
                do { taskNumber = ReadInt(); } while (taskNumber < 0 || taskNumber > sortedTasks.Count);

                    Console.WriteLine($"{sortedTasks[taskNumber - 1].ToString()}");
            }
        }


        public static User Login() //prihlaseni
        {
            Console.WriteLine("zadejte jmeno uzivatele");
            string usernameInput = ReadString();
            Console.WriteLine("zadejte heslo");
            string passwordInput = ReadString();

            User foundUser = users.Find(u => u.Username == usernameInput);
            if (foundUser != null && foundUser.Password == passwordInput)
            {
                Console.Clear();
                Console.WriteLine("logged in as " + foundUser);
                return foundUser;
            }
            else
            {
                Console.WriteLine("username or password is wrong, try again.");
                return null;
            }
        }

        public static void Register() //registrace
        {
            Console.WriteLine("zadejte uzivatelske jmeno:");
            string username = ReadString();
            if (users.Exists(u => u.Username == username))
            {
                Console.WriteLine("uzivatelke jmeno je jiz zabrane, zkuste znovu");
                return;
            }
            Console.WriteLine("zadejte heslo:");
            string password = ReadString();
            users.Add(new User(username, password));
            Console.WriteLine("Vitejte, " + username);
        }

        public static void Save() //ukladani
        {
            using (StreamWriter sw = new StreamWriter("uzivatele.txt"))
            {
                foreach (var user in users)
                {
                    string encodedPassword = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(user.Password));
                    sw.WriteLine($"{user.Username};{encodedPassword}");
                }
            }

            foreach (var user in users)
            {
                using (StreamWriter sw = new StreamWriter($"{user.Username}.txt"))
                {
                    foreach (var task in user.Tasks)
                    {
                        string finishedTime = task.TimeFinished.HasValue ? task.TimeFinished.Value.ToString("o") : "";
                        sw.WriteLine($"{task.Name};{task.Importance};{task.Isdone};{task.Description};{finishedTime}");
                    }

                }
            }
        }

        public static void Load() //nacitani
        {
            users.Clear();

            if (File.Exists("uzivatele.txt"))
            {
                foreach (var line in File.ReadAllLines("uzivatele.txt"))
                {
                    string[] parts = line.Split(';');
                    if (parts.Length >= 2) 
                    {
                        string username = parts[0];
                        string password = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(parts[1]));

                        User user = new User(username, password);

                        string path = $"{username}.txt";
                        if (File.Exists(path))
                        {
                            foreach (var taskLine in File.ReadAllLines(path))
                            {
                                string[] data = taskLine.Split(';');
                                if (data.Length >= 5)
                                {
                                    string name = data[0];
                                    int priority = int.Parse(data[1]);
                                    bool isDone = bool.Parse(data[2]);
                                    string description = data[3];
                                    DateTime? timeFinished = string.IsNullOrWhiteSpace(data[4]) ? null : DateTime.Parse(data[4]);

                                    Task task = new Task(name, priority, description, timeFinished);

                                    user.Tasks.Add(task);
                                }

                            }
                        }

                        users.Add(user);
                    }
                }
            }
        }


        public static void MarkDone(User loggedUser) //oznaci ukol za splneny
        {
            Console.WriteLine("vyberte dokonceny ukol");
            var undoneTasks = loggedUser.Tasks.Where(t => !t.Isdone).ToList();
            int index = SelectFromList(undoneTasks);
            loggedUser.Tasks[index].Importance = 0;
            loggedUser.Tasks[index].Isdone = true;
            loggedUser.Tasks[index].TimeFinished = DateTime.Now;
        }
        public static void LookForTask(User loggedUser) //dá uživateli možnost najit urcity ukol
        {
            Console.WriteLine("zadejte hledany ukol");
            string input = ReadString();

            var foundTasks = loggedUser.Tasks.FindAll(t => t.ToString().ToLower().Contains(input.ToLower()));
            foreach (var task in foundTasks)
            {
                DisplayWithPriority(task.Importance, task.ToString()); 
            }
        }
    }
}