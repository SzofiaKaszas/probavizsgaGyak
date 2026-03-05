using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace KonyvtarAsztali
{
    public class Program
    {
        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();
        [STAThread]
        public static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--stat") { 
                AllocConsole();
                try
                {
                    var stat = new Statistics();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    Environment.Exit(1);
                }
                Console.WriteLine("Press ENTER to exit...");
                Console.ReadLine();
                Environment.Exit(0);
            }
            else
            {
                App.Main();
            }
        }
    }
}
