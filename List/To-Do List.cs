using System;
using System.Collections.Generic;
using System.IO;

namespace List
{
    internal class To_Do_List
    {
        class Task
        {
            public int Id {  get; set; }
            public string Description { get; set; }

            public Task (int id,string description)
            {
                Id = id;
                Description = description;
            }
            public override string ToString()
            {
                return Id + " " + Description;
            }
        }
        class TodoList
        {
            private const string FilePath = "task.txt";

            public static List<Task> LoadTasks()
            {
                var tasks = new List<Task>();
                if (File.Exists(FilePath))
                {
                    string[] lines = File.ReadAllLines(FilePath);
                    foreach (string line in lines)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length == 2 && int.TryParse(parts[0],out int id))
                        {
                            tasks.Add(new Task(id,parts[1]));
                        }
                    }
                }
                return tasks;

            }
            public static void SaveTasks(List<Task> tasks)
            {
                List<string> lines = new List<string>();
                foreach (Task task in tasks)
                {
                    lines.Add(task.Id + "|" + task.Description);
                }
                File.WriteAllLines(FilePath, lines.ToArray());
            }

            public static void AddTask(List<Task> tasks)
            {
                Console.Write("Введите описание задачи: ");
                string description = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(description))
                {
                    int newId;
                    if (tasks.Count > 0)
                    {
                        int maxId = 0;
                        foreach (Task t in tasks)
                        {
                            if (t.Id > maxId)
                            {
                                maxId = t.Id;
                            }
                        }
                        newId = maxId + 1;
                    }
                    else
                    {
                        newId = 1;
                    }

                    tasks.Add(new Task(newId, description));
                    SaveTasks(tasks);
                    Console.WriteLine("Задача добавлена!");
                }
                else
                {
                    Console.WriteLine("Описание задачи не может быть пустым!");
                }
            }

            public static void ViewTasks(List<Task> tasks)
            {
                if (tasks.Count == 0)
                {
                    Console.WriteLine("Список задач пуст.");
                }
                else
                {
                    Console.WriteLine("\n--- Список задач ---");
                    foreach (Task task in tasks)
                    {
                        Console.WriteLine(task.ToString());
                    }
                }
            }

            public static void RemoveTask(List<Task> tasks)
            {
                ViewTasks(tasks);
                if (tasks.Count == 0) return;

                Console.Write("Введите номер задачи для удаления: ");
                if (int.TryParse(Console.ReadLine(), out int taskNumber))
                {
                    Task taskToDelete = null;
                    foreach (Task t in tasks)
                    {
                        if (t.Id == taskNumber)
                        {
                            taskToDelete = t;
                            break;
                        }
                    }

                    if (taskToDelete != null)
                    {
                        tasks.Remove(taskToDelete);
                        RenumberTasks(tasks);
                        SaveTasks(tasks);
                        Console.WriteLine("Задача №" + taskNumber + " удалена!");
                    }
                    else
                    {
                        Console.WriteLine("Задача с таким номером не найдена!");
                    }
                }
                else
                {
                    Console.WriteLine("Введите корректный номер задачи!");
                }
            }

            private static void RenumberTasks(List<Task> tasks)
            {
                for (int i = 0; i < tasks.Count; i++)
                {
                    tasks[i].Id = i + 1;
                }
            }
        }
        

        public static void MyList()
        {
            while (true)
            {
                List<Task> tasks = TodoList.LoadTasks();

                Console.WriteLine($"\n\t Укажите действие , цифрой!");
                Console.WriteLine($"1.Добавить задачу.\n2.Просмотр задачу. \n3.Удаление задачу. \n4.Выход");
                
                if (byte.TryParse(Console.ReadLine(), out byte selection_menu))
                {
                    switch (selection_menu)
                    {
                        case 1:
                            TodoList.AddTask(tasks);
                            break;
                        case 2:
                            TodoList.ViewTasks(tasks);
                            break;
                        case 3:
                            TodoList.RemoveTask(tasks);
                            break;
                        case 4:
                            Console.WriteLine("Всего хорошего!");
                            return;
                        default:
                            Console.WriteLine("Введите цифру от 1-4");
                            break;

                    }
                }
                else
                {
                    Console.WriteLine("Введите цифру от 1-4");
                }
            }
        }
    }
}
