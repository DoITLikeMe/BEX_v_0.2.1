using System.Security.Cryptography.X509Certificates;

namespace BEX_v_0._2._0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BEXCORE bexcore = new BEXCORE();
            bool choise = true;
            while(choise)
            {
               
                Console.WriteLine("Please Give me the options: ");
                Console.WriteLine("load: Load existing data");
                Console.WriteLine("print: Print existing data");
                Console.WriteLine("save: Save existing data");
                Console.WriteLine("addnote: Loading given note to memory");
                Console.WriteLine("removenote: remove given note");
                Console.WriteLine("help: giving help to the user");
                Console.WriteLine("exit: exiting the proggram");
                string input = Console.ReadLine();
                string InputLower = input.ToLower();

                if (InputLower == "load")
                {
                    Console.WriteLine("----Loading memory----");
                    bexcore.LoadMemory();
                    Console.WriteLine("Memory loaded");
                }
                else if (InputLower == "print")
                {
                    Console.WriteLine("----Printing memory----");
                    bexcore.PrintMemory();
                }
                else if (InputLower == "addnote")
                {
                    Console.WriteLine("Please give me a note:   ");
                    string GivenNote = Console.ReadLine();
                    bexcore.AddNote(GivenNote);
                }
                else if (InputLower== "removenote")
                {
                    bexcore.RemoveNote();

                }
                else if (InputLower == "help")
                {
                    Console.WriteLine("----Help----");
                    Console.WriteLine("load: Load existing data");
                    Console.WriteLine("print: Print existing data");
                    Console.WriteLine("save: Save existing data");
                    Console.WriteLine("addnote: Loading given note to memory");
                    Console.WriteLine("exit: exiting the proggram");
                }
                else if (InputLower == "save")
                {
                    Console.WriteLine("----Saving memory----");
                    bexcore.SaveMemory();
                    Console.WriteLine("Memory saved");
                }
                else if (InputLower == "exit")
                {
                    Console.WriteLine("Exiting the program...");
                    choise = false;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please try again.");
                }
            }
        }
    }
}
