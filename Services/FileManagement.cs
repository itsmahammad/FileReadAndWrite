using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ConsoleApp5.Services
    {
    public class FileManagement : IFileManagement
        {

        public void FileDelete(string path)
            {
            if (File.Exists(path))
                {
                File.Delete(path);
                Console.WriteLine($"File '{path}' deleted successfully.");
                }
            else
                {
                Console.WriteLine($"File '{path}' does not exist.");
                }
            }

        public void FileRead(string path, string text)
            {
            using (StreamReader reader = new StreamReader(path))
                {
                string fileContent = reader.ReadToEnd();
                Console.WriteLine("Current file content:");
                Console.WriteLine(fileContent);
                }
            }

        public void FileUpdate(string path, string text)
            {
            using (StreamWriter tw = new StreamWriter(path))
                {
                File.WriteAllText(path, text);
                tw.Close();
                }
            }

        public void FileWrite(string path, string text)
            {
            using (StreamWriter tw = new StreamWriter(path))
                {
                File.AppendAllText(path, text);
                tw.Close();
                }
            }
        }
    }
