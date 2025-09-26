using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pharmarcy_System
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new login());
        }
    }

    public class DatabaseConnection
    {
        public static string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=D:\\c#\\Pharmarcy_System\\Database\\pharmacyDB.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
    }

    public class applicationValidations
    {
        public static bool IsNumeric(string value)
        {
            return int.TryParse(value, out _) || decimal.TryParse(value, out _) || long.TryParse(value, out _) || float.TryParse(value, out _);
        }
    }
}
