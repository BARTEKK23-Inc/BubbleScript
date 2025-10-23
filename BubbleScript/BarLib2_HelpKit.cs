using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarLib2
{
    public static class HelpKit
    {
        public static void ShowCommand(string name, string description)
        {
            Console.WriteLine($"{name} -- {description}");
        }
    }
}
