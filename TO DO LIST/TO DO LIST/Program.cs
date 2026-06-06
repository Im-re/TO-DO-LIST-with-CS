List<string> TASKS = new List<string>();

if (File.Exists("TaskSaveFile.txt"))
{
    TASKS.AddRange(File.ReadAllLines("TaskSaveFile.txt"));
}

while (true)
{
    Console.WriteLine("1 to add a task , 2 to view tasks , 3 to remove a task");
    string Answer = Console.ReadLine();
    if (int.TryParse(Answer, out int choice))
    {
        switch(choice) //i use switch for pratcice but if else is also good for this case
        {
            case 1:
                Console.WriteLine("Enter the task you want to add:");
                string task = Console.ReadLine();
                TASKS.Add(task);
                File.WriteAllLines("TaskSaveFile.txt", TASKS);
                break;

            case 2:
                Console.WriteLine("Your tasks:");
                for (int i = 0; i < TASKS.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {TASKS[i]}");
                }
                break;

                case 3:
                Console.WriteLine("For delete task write a number:");
                string choiceNumber = Console.ReadLine();
                if(int.TryParse(choiceNumber, out int taskNumber)) { 
                if (taskNumber > 0 && taskNumber <= TASKS.Count)
                {
                    taskNumber = taskNumber - 1; // Adjust for zero-based index
                    TASKS.RemoveAt(taskNumber);
                    File.WriteAllLines("TaskSaveFile.txt", TASKS);
                    break;
                }
                else if (TASKS.Count <= 0)
                {
                    Console.WriteLine("No tasks to delete.");
                }
                else
                {
                    Console.WriteLine("Invalid task number.");
                }
                }
                else
                {
                    Console.WriteLine("Pls enter a valid number.");
                }
                break;
               
                default:
                Console.WriteLine("Pls enter a valid choice.");
                break;
        }
    }
    else
    {
        Console.WriteLine("Pls enter a valid number.");
    }
}
