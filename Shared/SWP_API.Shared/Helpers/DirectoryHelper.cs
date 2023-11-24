using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.Shared.Helpers
{
    public static class DirectoryHelper
    {
        public static string CreateDirectory(string directory)
        {
            if (!System.IO.Directory.Exists(directory))
            {
                System.IO.Directory.CreateDirectory(directory);
            }

            return directory;
        }
        public static async Task<string> CreateDirectoryAsync(string directory)
        {
            if (!System.IO.Directory.Exists(directory))
            {
                await Task.Run(() => System.IO.Directory.CreateDirectory(directory));
            }

            return directory;
        }

    }
}
