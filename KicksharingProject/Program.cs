using KicksharingProject;

internal static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        bool exitProgram = false;

        while (!exitProgram)
        {
            using (var formLogin = new FormLogin())
            {
                if (formLogin.ShowDialog() == DialogResult.OK)
                {
                    using (var formScooters = new FormScooters(
                        formLogin.CurrentUser,
                        formLogin.isGuest))
                    {
                        if (formScooters.ShowDialog() == DialogResult.Cancel)
                        {
                            continue;
                        }
                        else
                        {
                            exitProgram = true;
                        }
                    }
                }
                else
                {
                    exitProgram = true;
                }
            }
        }
    }
}