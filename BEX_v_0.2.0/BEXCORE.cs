using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BEX_v_0._2._0
{
    internal class BEXCORE
    {
        private string _path = "data.json";

        public BEXCLASS Memory { get; set; }

        public void LoadMemory()
        {
            string json =  File.ReadAllText(_path);
            Memory = JsonSerializer.Deserialize<BEXCLASS>(json);

        }
        public void SaveMemory()
        {
            string json = JsonSerializer.Serialize(Memory, new JsonSerializerOptions
            {
                WriteIndented = true
            });
                File.WriteAllText(_path, json);
        }

        public void PrintMemory()
        {
            Console.WriteLine("---BEX's current memory---");
            Console.WriteLine($"MY Creator's name:   {Memory.User.Name}");
            Console.WriteLine($"His age:    {Memory.User.Age}");
            Console.WriteLine("And His interests");
            foreach (var interests in Memory.User.Interests)
            {
                Console.WriteLine($" - {interests}");
            }
            string AnswerLower;
            bool choise= true;
            while (choise == true)
            {
                Console.WriteLine("Do you want to see the notes? (YES /NO ");
                string answer = Console.ReadLine();
                AnswerLower = answer.ToLower();

                if (AnswerLower == "yes")
                {
                    Console.WriteLine("Here are the notes:");
                    foreach (var note in Memory.Notes)
                    {
                        Console.WriteLine($" - {note}");
                    }
                    choise = false;
                }
                else if (AnswerLower == "no")
                {
                    Console.WriteLine("Ok, I won't show you the notes.");
                    choise = false;
                }
                else
                {
                    Console.WriteLine("Invalid answer. Please answer with YES or NO.");
                    
                }
            }
        }

        public void AddNote(string note)
        {
            Memory.Notes.Add(note);
            SaveMemory();
        }

        public void RemoveNote()
        {
            int notenumber =0;
            Console.WriteLine("Here are the notes");
            foreach (var note in Memory.Notes)
            {
                Console.WriteLine($"note index: {notenumber} - {note}");
                notenumber++;
            }
            bool givennum= true;
            while (givennum)
            {
                Console.WriteLine("please give me the index of the note to delete (or give the character 'a'):  ");
                string num = Console.ReadLine();
                bool trial = int.TryParse(num, out int truth);
                if (trial)
                {
                    if (truth >= 0 && truth < Memory.Notes.Count)
                    {
                        Memory.Notes.RemoveAt(truth);
                        SaveMemory();
                        givennum = false;
                    }
                    else
                    {
                        Console.WriteLine("The given number is not a valid index. Please try again.");
                        continue;
                    }

                }
                else if (num == "a")
                {
                    Console.WriteLine("Ok, I won't delete any notes.");
                    givennum = false;
                }
                else
                {
                    Console.WriteLine("The given number is not a valid value. Please try again");
                }
            }
            
        }
    }
}
