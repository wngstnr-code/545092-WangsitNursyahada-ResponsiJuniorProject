using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace ResponsiJunpro;

public static class Dialog
{
    public static async Task<bool> ShowAsync(Window owner, string title, string message, bool confirm = false)
    {
        bool result = false;

        var window = new Window
        {
            Title = title,
            Width = 400,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        var okButton = new Button
        {
            Content = confirm ? "Ya" : "OK",
            Width = 90,
            HorizontalContentAlignment = HorizontalAlignment.Center
        };
        okButton.Classes.Add("accent");
        okButton.Click += (_, _) => { result = true; window.Close(); };

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 8
        };
        buttons.Children.Add(okButton);

        if (confirm)
        {
            var noButton = new Button
            {
                Content = "Tidak",
                Width = 90,
                HorizontalContentAlignment = HorizontalAlignment.Center
            };
            noButton.Click += (_, _) => window.Close();
            buttons.Children.Add(noButton);
        }

        var content = new StackPanel { Margin = new Thickness(20), Spacing = 18 };
        content.Children.Add(new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap });
        content.Children.Add(buttons);
        window.Content = content;

        await window.ShowDialog(owner);
        return result;
    }
}
