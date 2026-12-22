using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;

namespace WebApplication2;

// Эти настройки нужны только для локального запуска с помощью Start-Leonida.cmd.
internal static class LocalLaunch
{
    internal static void OpenWhenReady(WebApplication app)
    {
        const int standardPort = 5186;
        var busy = IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners()
            .Any(p => p.Port == standardPort && (p.Address.Equals(IPAddress.Loopback)
                || p.Address.Equals(IPAddress.Any) || p.Address.Equals(IPAddress.IPv6Any)));
        app.Urls.Clear();
        app.Urls.Add($"http://127.0.0.1:{(busy ? 0 : standardPort)}");
        app.Lifetime.ApplicationStarted.Register(() =>
        {
            var url = app.Urls.FirstOrDefault();
            Console.WriteLine($"Leonida Wiki  {url}    Ctrl+C — остановить сайт");
            if (app.Configuration.GetValue<bool>("CheckLaunch"))
            {
                var files = app.Environment.WebRootFileProvider;
                var ready = url != null && url.StartsWith("http://127.0.0.1:", StringComparison.Ordinal)
                    && files.GetFileInfo("site.css").Exists && files.GetFileInfo("img/hero.jpg").Exists;
                Console.WriteLine(ready ? "Leonida launch OK" : "Launch check failed");
                Environment.ExitCode = ready ? 0 : 1;
                app.Lifetime.StopApplication();
                return;
            }
            if (url == null || !url.StartsWith("http://127.0.0.1:", StringComparison.Ordinal)) return;
            try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
            catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException)
            {
                Console.WriteLine("Откройте показанный адрес в браузере.");
            }
        });
    }

    internal static string DataFolder(string contentRoot)
    {
        var parent = Directory.GetParent(contentRoot);
        if (parent != null && File.Exists(Path.Combine(parent.FullName, "Leonida-Wiki.slnx")))
        {
            // В общей папке «6» готовое приложение и исходники используют одну базу.
            var local = Path.Combine(parent.FullName, "App_Data");
            var installed = Path.GetFullPath(Path.Combine(parent.FullName, "..", "Leonida-Windows", "App_Data"));
            if (!File.Exists(Path.Combine(local, "leonida.db")) && !File.Exists(Path.Combine(local, "owner.lwb"))
                && File.Exists(Path.Combine(installed, "leonida.db")))
                return installed;
            return local;
        }
        return Path.Combine(contentRoot, "App_Data");
    }
}
