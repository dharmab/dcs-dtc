using System.Globalization;
using DTC.Utilities;
using DTC.Utilities.Network;

namespace DTC;

static class Program
{
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    /// using System.Globalization;
    [STAThread]
    static void Main()
    {
        var culture = CultureInfo.InvariantCulture;

        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        var storage = FileStorage.FromIniFile();
        var settings = new Settings(storage);
        var services = new AppServices(storage, settings, new TcpScriptSender(settings));
        var form = new New.UI.Base.MainForm(services);

        Application.Run(form);
    }
}
