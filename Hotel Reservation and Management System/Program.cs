using Hotel_Reservation_and_Management_System.Data;

namespace Hotel_Reservation_and_Management_System
{
    internal static class Program
    {
        /// <summary>
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            try
            {
                new UserRepository().EnsureDefaultAdmin();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


            Application.Run(new frmLogin());
        }
    }
}