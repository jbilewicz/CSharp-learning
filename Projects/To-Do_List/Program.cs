using System;
using System.Collections.Generic;
using System.Threading;
using System.IO;

List<ToDoItem> tasks = new List<ToDoItem>();

void menu()
{
    Console.WriteLine("1.Add Task\n2.Show Tasks\n3.Edit Task\n4.Remove Task\n5.Exit");
}

bool isRunning = true;

void saveData()
{
    List<string> output = new List<string>();
    foreach (var task in tasks)
    {
        output.Add($"{task.Name}|{task.Category}");
    }
    File.WriteAllLines("tasks.txt", output);
}

static Category category()
{
    Console.WriteLine("1. Job,\n2. Home,\n3. Shopping,\n4. Study,\n5. Entertainment,\n6. Other");
    while (true)
    {
        var key = Console.ReadKey(true);
        switch (key.Key)
        {
            case ConsoleKey.D1:
                Console.WriteLine($"You chose \"Job\"");
                return Category.Job;
            case ConsoleKey.D2:
                Console.WriteLine($"You chose \"Home\"");
                return Category.Home;
            case ConsoleKey.D3:
                Console.WriteLine($"You chose \"Shopping\"");
                return Category.Shopping;
            case ConsoleKey.D4:
                Console.WriteLine($"You chose \"Study\"");
                return Category.Study;
            case ConsoleKey.D5:
                Console.WriteLine($"You chose \"Entertainment\"");
                return Category.Entertainment;
            case ConsoleKey.D6:
                Console.WriteLine($"You chose \"Other\"");
                return Category.Other;
            default:
                Console.WriteLine("Wrong choice, try again (1-6).");
                break;
        }
    }
}

void addTask()

{
    try
    {
        Console.Clear();
        Console.WriteLine("Enter task name:");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new Exception("Task name cannot be empty!");
        }
        Console.Clear();
        Console.WriteLine("Choose category: ");
        Category selectedCategory = category();
        Thread.Sleep(1500);
        Console.Clear();
        ToDoItem newTask = new ToDoItem(name, selectedCategory);
        tasks.Add(newTask);
        Console.WriteLine("Task created!!!");
        saveData();
        Thread.Sleep(1500);
        Console.Clear();
    }
    
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

void showTasks()
{
    Console.Clear();
    Console.WriteLine("Your tasks:");

    if (tasks.Count == 0)
    {
        Console.WriteLine("You don't have any tasks yet!");
    }
    else
    {
        for (int i = 0; i < tasks.Count; i++)
        {
            Console.WriteLine($"{i + 1}.{tasks[i].Name}\t{tasks[i].Category}");
        }
    }
    Console.WriteLine("Press any button for exit.");
    Console.ReadKey(true);
    Console.Clear();
}

void removeTask()
{
    Console.Clear();
    if (tasks.Count == 0)
    {
        Console.WriteLine("You don't have any tasks yet!!!");
    }
    else
    {
        for (int i = 0; i < tasks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {tasks[i].Name}");
        }

        Console.WriteLine("\nEnter the number of the task to remove:");

        string? input = Console.ReadLine();

        if (int.TryParse(input, out int taskNumber))
        {
            if (taskNumber > 0 && taskNumber <= tasks.Count)
            {
                tasks.RemoveAt(taskNumber - 1);
                Console.WriteLine("Task removed successfully!");
            }
            else
            {
                Console.WriteLine("Invalid task number.");
            }
        }
        else
        {
            Console.WriteLine("Please enter a valid number.");
        }
    }
    saveData();
    Thread.Sleep(1500);
    Console.Clear();
}

void editTask()
{
    Console.Clear();
    Console.WriteLine("Choose your task: ");
    if (tasks.Count == 0)
    {
        Console.WriteLine("You don't have any tasks yet!!!");
        Console.WriteLine("Press any button to return.");
    }
    else
    {
        for (int i = 0; i < tasks.Count; i++)
        {
            Console.WriteLine($"{i + 1}.{tasks[i].Name}\t{tasks[i].Category}");
        }
    }
    string? input = Console.ReadLine();

    if (int.TryParse(input, out int choice))
    {
        if (choice > 0 && choice <= tasks.Count)
        {
            ToDoItem taskToEdit = tasks[choice - 1];
            Console.Clear();
            Console.WriteLine($"Editing: {taskToEdit.Name}");
            Console.WriteLine("What do you want to change? (1 - Name, 2 - Category)");
            var editChoice = Console.ReadKey(true).Key;

            if (editChoice == ConsoleKey.D1)
            {
                Console.Clear();
                Console.WriteLine("Enter new name:");
                string? newName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newName))
                {
                    Console.Clear();
                    taskToEdit.Name = newName;
                    Console.WriteLine("Name updated!");
                }
            }
            else if (editChoice == ConsoleKey.D2)
            {
                Console.WriteLine("Choose new category:");
                taskToEdit.Category = category();
                Console.WriteLine("Category updated!");

            }
            Thread.Sleep(1500);
            saveData();
        }
    }


}

if (File.Exists("tasks.txt"))
{
    var lines = File.ReadAllLines("tasks.txt");
    foreach (var line in lines)
    {
        var parts = line.Split('|');
        if (parts.Length == 2)
        {
            Category cat = Enum.Parse<Category>(parts[1]);
            tasks.Add(new ToDoItem(parts[0], cat));
        }
    }
}
while (isRunning)
{
    Console.Clear();
    menu();
    Console.WriteLine("Choose option (1-5)");
    ConsoleKeyInfo keyInfo = Console.ReadKey(true);
    char choice = keyInfo.KeyChar;

    switch (choice)
    {
        case '1':
            addTask();
            break;
        case '2':
            showTasks();
            break;
        case '3':
            editTask();
            break;
        case '4':
            removeTask();
            break;
        case '5':
            isRunning = false;
            break;
    }

}
enum Category
{
    Job,
    Home,
    Shopping,
    Study,
    Entertainment,
    Other
}

class ToDoItem
{
    public string Name { get; set; }
    public Category Category { get; set; }

    public ToDoItem(string name, Category category)
    {
        Name = name;
        Category = category;
    }
}