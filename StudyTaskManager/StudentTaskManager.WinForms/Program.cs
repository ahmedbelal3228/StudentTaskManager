namespace StudentTaskManager.WinForms;

using StudentTaskManager.Data; 

internal static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.

        ApplicationConfiguration.Initialize();
        // Create the database file and tables before the form needs them.
        clsDatabase.Initialize(); 
        Application.Run(new frmMain());
    }
}