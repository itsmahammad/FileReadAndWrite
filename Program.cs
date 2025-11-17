namespace ConsoleApp5;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

internal class Program
        {
        static void Main(string[] args)
            {
        string path = "C:\\Users\\birinci novbe\\Desktop\\ConsoleApp5\\Database\\Database.txt";
        Console.WriteLine("Write text");
        string text = Console.ReadLine();
        File.WriteAllText(path, text);
        File.AppendAllText(path, text);
        //File.WriteAllText(path, text);
        //File.Delete(path);
            }
        }
    
