using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5.Services
    {
    internal interface IFileManagement
        {
        public void FileWrite(string path, string text);

        public void FileRead(string path, string text);
        public void FileDelete(string path);
        public void FileUpdate(string path, string text);
        }
    }
