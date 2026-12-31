using System.IO;
using System.Windows;
using BambuBar.Services;
using static BambuBar.UI.Ui;

namespace BambuBar.UI;

/// <summary>From "a newer version is available" to the running installer: download, a question, start.</summary>
public static class UpdateFlow
{
    private static UpdateDownload Files => UpdateDownload.Shared;

    /// <summary>What an offer says below its title.</summary>
    public static string Detail(UpdateChecker.Release release) => UpdateDownload.CanInstall(release)
        ? $"You have {UpdateChecker.Shared.CurrentVersion}. The update is downloaded here and starts after a question; settings and printers stay."
        : $"You have {UpdateChecker.Shared.CurrentVersion}. Download and run the new installer; settings and printers stay.";

    public static bool IsDownloading => Files.Current is UpdateDownload.Step.Downloading;

    /// <summary>The offer's main button, or the progress while the installer is on its way.</summary>
    public static FrameworkElement Action(UpdateChecker.Release release, bool accent = false, bool small = false)
    {
        if (Files.Current is UpdateDownload.Step.Downloading d)
            return Row(10, Text($"Downloading… {d.Percent}%", 12, color: Theme.Secondary), Push("Cancel", Files.Cancel, small: small));
        var title = Files.IsReady(release) ? "Install Now" : UpdateDownload.CanInstall(release) ? "Update" : "Download";
        return Push(title, () => _ = Run(release), accent: accent, small: small);
    }

    public static async Task Run(UpdateChecker.Release release)
    {
        if (!UpdateDownload.CanInstall(release))
        {
            Open(release.PageUrl);
            UpdateChecker.Shared.DismissOffer();
            return;
        }
        try
        {
            if (!await Files.Download(release)) return;
            if (!Ask($"Creality Monitor {release.Version} is ready to install.\n\nInstall it now? Creality Monitor closes and starts again afterwards. Running prints are not affected.",
                    "Install update", MessageBoxImage.Question)) return;
            Files.Launch(release);
        }
        catch (IOException)
        {
            if (Ask("The update could not be downloaded or verified.\n\nOpen the download page?", "Install update", MessageBoxImage.Warning))
                Open(release.PageUrl);
        }
    }

    private static bool Ask(string message, string title, MessageBoxImage image) =>
        MessageBox.Show(L10n.T(message), L10n.T(title), MessageBoxButton.YesNo, image) == MessageBoxResult.Yes;
}
