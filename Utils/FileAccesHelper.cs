using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace acalderonS5Online.Utils
{
    public class FileAccesHelper
    {
        public static string GetFolderPath(string filename)
        { 
            return System.IO.Path.Combine(FileSystem.AppDataDirectory, filename);
        }
    }
}
