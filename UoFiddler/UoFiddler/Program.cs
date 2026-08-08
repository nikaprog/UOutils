/***************************************************************************
 *
 * $Author: Turley
 * 
 * "THE BEER-WARE LICENSE"
 * As long as you retain this notice you can do whatever you want with 
 * this stuff. If we meet some day, and you think this stuff is worth it,
 * you can buy me a beer in return.
 *
 ***************************************************************************/

using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace UoFiddler
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                string[] args = Environment.GetCommandLineArgs();
                foreach (var x in args) {
                    if (x == "-h") {
                        Console.WriteLine("command line args...");
                        Console.WriteLine("-export <uop> (file without path)");
                        Console.WriteLine("-export <mul> (file without path)");
                    }
                }

                Console.CancelKeyPress += delegate {
                    System.Diagnostics.StackTrace t = new System.Diagnostics.StackTrace();
                    Console.WriteLine("===", t.ToString());


                };

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Options.Startup();



                Application.Run(new UoFiddler());
                Options.Save();
                FiddlerControls.Map.SaveMapOverlays();
            }
            catch (Exception err)
            {
                Clipboard.SetDataObject(err.ToString(), true);
                Application.Run(new ExceptionForm(err));
            }
        }
    }
}
