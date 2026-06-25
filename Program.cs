using System.Linq.Expressions;
using System.Numerics;

namespace tasktracer_project
{
  
    internal class Program
    {
        static string[] arraytasks = new string[100];
        static int taskindex = 0;
        static void Main(string[] args)
        { 
            //Welcome Message
            Console.WriteLine("Please,Enter Your Name");
            string name =Console.ReadLine();
            Console.WriteLine($"                                         Welcome, {name} To My TaskTracker                                        \n");

            while (true)
            {
                Console.WriteLine("  ##!  Please,Enter Your Letter Choise ");
                string[] arraychoise = new string[] { " 1_ Add Task ", " 2_View All Task ", " 3_Mark Task Complete ", " 4_Remove Task ", " 5_Exit" };
                foreach (var item in arraychoise)
                {
                    Console.WriteLine($"{item}\n");
                }
                char choise = Convert.ToChar(Console.ReadLine());

                switch (choise)
                {
                    case '1':
                        //Add Task
                        addtask();
                        break;
                    case '2':
                        //View All Task
                        viewtasks();
                        break;
                    case '3':
                        //Mark Task Complete
                        Markcomplete();
                        break;
                    case '4':
                        //Remove Task
                        removetask();
                        break;
                    case '5':
                        //Exit
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("please enter choise from 1 to 5 ");
                        break;

                }
            }  
        }



        static void addtask()
        {
            Console.WriteLine("Please Enter Your NewTask ....");
            string newtask = Console.ReadLine();
            arraytasks[taskindex] = newtask;
            Console.WriteLine("task added success");
            taskindex++;
        }
       
       
            static void viewtasks()
            {
                Console.WriteLine("tasks list : ");
                for (int i = 0; i < taskindex; i++)
                {
                    if (arraytasks[i] != null)
                        Console.WriteLine($"{i+1}- {arraytasks[i]}");
                }
            }
        
        static void Markcomplete()
        {
            Console.WriteLine("Please Enter Number Task id Completed ...");
           int taskid =int.Parse( Console.ReadLine());
            arraytasks[taskid] = arraytasks[taskid] + " --COMPLETED";
        }
        static void removetask()
        {
            Console.WriteLine("Enter taskid would be remove");   
            int taskidr = int.Parse(Console.ReadLine());
            Console.WriteLine("task is removed");
            arraytasks[taskidr] = null;
        }
    }
}
