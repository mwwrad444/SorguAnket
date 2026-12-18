namespace SorguAnket
{
    internal static class Program
    {
        // Proqramın başlanğıc nöqtəsi
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
