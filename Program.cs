using TermoCSharp.Services;
using TermoCSharp.UI;

namespace TermoCSharp;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        var service = new JogoTermoService();
        Application.Run(new MainForm(service));
    }
}
