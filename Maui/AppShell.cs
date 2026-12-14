namespace Maui
{
    public class AppShell : Shell
    {
        public AppShell()
        {
            Title = "Maui";

            Items.Add(new ShellContent
            {
                Title = "Home",
                Route = nameof(MainPage),
                ContentTemplate = new DataTemplate(typeof(MainPage))
            });
        }
    }
}
