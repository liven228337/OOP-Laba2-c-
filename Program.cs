using SubscriptionsWinFormsLab2.Data;
using SubscriptionsWinFormsLab2.Forms;

namespace SubscriptionsWinFormsLab2;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Database.Initialize();
        Application.Run(new MainForm());
    }
}
