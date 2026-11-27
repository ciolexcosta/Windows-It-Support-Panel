using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Navigation;
using PainelSuporteTI.Services;

namespace PainelSuporteTI;

/// <summary>
/// [PT-BR] Janela moderna de dialogo com informacoes de sobre, versao, autor e licenca.
/// [EN]    Modern dialog window displaying about info, version, author, and license.
/// </summary>
public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
        AplicarIdioma();
        MouseDown += AboutWindow_MouseDown;
    }

    private void AboutWindow_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left)
        {
            DragMove();
        }
    }

    private void AplicarIdioma()
    {
        TxtDialogTitle.Text = LocalizationService.Get("AboutTitle");
        TxtDialogAppName.Text = LocalizationService.Get("AboutAppName");
        TxtDialogSubtitle.Text = LocalizationService.Get("AboutSubtitle");
        TxtLabelAuthor.Text = LocalizationService.Get("AboutAuthor") + ":";
        TxtLabelLicense.Text = LocalizationService.Get("AboutLicense") + ":";
        BtnDialogClose.Content = LocalizationService.Get("AboutClose");
    }

    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = e.Uri.AbsoluteUri,
                UseShellExecute = true
            });
        }
        catch
        {
            // [PT-BR] Ignora falha de abertura de navegador
            // [EN]    Swallow browser navigation failure
        }
        e.Handled = true;
    }
}
