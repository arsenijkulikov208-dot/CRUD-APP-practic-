using System.Security.Cryptography;
using  System.Text.Json;

namespace Progrsm 
{ 
    class Program
    {
        static void Main(string[] args)
        {
            var repository = new JsonRepository<TaskItem>();
            var tasks = repository.Load();

            while (true) 
            {
                Console.WriteLine("0 - Exit \n" +
                                  "1 - Create of tasks \n" +
                                  "2 - Read of tasks \n" +
                                  "3 - Update of tasks \n" +
                                  "4 - Delete of tasks \n"
                                  );
                string? UserInput = Console.ReadLine();

                switch (UserInput) 
                {
                    case "0":
                        break;

                    case "1":
                        Console.WriteLine("Please enter Name :");
                        string nameTask = Console.ReadLine() ?? string.Empty;

                        Console.WriteLine("Write the content of the problem");
                        string tasksStatement = Console.ReadLine() ?? string.Empty;

                        int newId;

                        if (tasks.Count == 0)
                        {
                            newId = 1;
                        }
                        else { newId = tasks.Max(t => t.Id) + 1; }

                        var newTask = new TaskItem
                        {
                            Id = newId,
                            Name = nameTask,
                            Task = tasksStatement
                        };

                        tasks.Add(newTask);
                        repository.Save(tasks);

                        Console.WriteLine("Task added");
                        break;

                    case "2":
                        if (tasks.Count == 0)
                        {
                            Console.WriteLine("The task list is empty");
                        }
                        else
                        {
                            foreach(var item in tasks)
                            {  
                                Console.WriteLine($"Number:{item.Id}, Name:{item.Name}\n" +
                                                                        $"{item.Task}\n" +
                                                                        $"Date: {item.CreatedDate}"
                                                                        ); 
                            }
                        }
                    break;

                    case "3":
                        Console.WriteLine("Please enter number of tasks:");
                        int.TryParse(Console.ReadLine(), out int updateId);

                        var tasksToUpdate = tasks.FirstOrDefault(t => t.Id == updateId);
                        if (tasksToUpdate == null) 
                        { 
                            Console.WriteLine("Number is not found");
                        break;
                        }

                        Console.WriteLine("Please, update Name (Press Enter to keep the name unchanged):");
                        var nameUpdate = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(nameUpdate))
                            {tasksToUpdate.Name = nameUpdate;}
                        else {Console.WriteLine("Name not updated");}  

                        Console.WriteLine("Please, update content (Press Enter to keep the content unchanged)");
                        var contentUpdate = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(contentUpdate))
                             { tasksToUpdate.Task = contentUpdate; }
                        else { Console.WriteLine("Сontent not updated"); }

                        repository.Save(tasks);

                        Console.WriteLine("Update completed");

                        break;

                    case "4":
                        Console.WriteLine("Please enter number of tasks:");
                        int.TryParse(Console.ReadLine(), out int deleteId);

                        var tasksToDelete = tasks.FirstOrDefault(d => d.Id == deleteId);
                        if (tasksToDelete == null)
                        {
                            Console.WriteLine("Number is not found");
                            break;
                        }

                        tasks.Remove(tasksToDelete);

                        repository.Save(tasks);

                        Console.WriteLine("Delete completed");

                     break;

                    default: Console.WriteLine("Incorrect Input");
                        return;
                }
            }
        }

        public class TaskItem
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Task { get; set; } = string.Empty;
            public DateTime CreatedDate { get; set; } = DateTime.Now;
        }

        public class JsonRepository<T>
        {
            private readonly string _TaskFile = "data.json";

            public List<T> Load()
            {
                if (!File.Exists(_TaskFile))
                    return new List<T>();

            
                string ReadJson = File.ReadAllText(_TaskFile);
                return JsonSerializer.Deserialize<List<T>>(ReadJson) ?? new List<T>();
            }

            public void Save(List<T> items)
            {
                string SaveJson = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });

                File.WriteAllText(_TaskFile, SaveJson);
            }
        }
    }
}