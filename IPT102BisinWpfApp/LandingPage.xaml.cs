using System.Windows;
using System.Windows.Media.Animation;
using Microsoft.Extensions.DependencyInjection;

namespace IPT102BisInWpfApp
{
    public partial class LandingPage : Window
    {
        public LandingPage()
        {
            InitializeComponent();
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            btnEnter.IsEnabled = false;

            // Start the spinner animation
            var spinner = (Storyboard)FindResource("SpinnerStoryboard");
            spinner.Begin();

            // Start the fade-out transition
            var fadeOut = (Storyboard)FindResource("FadeOutStoryboard");
            fadeOut.Begin();
        }

        private void FadeOutStoryboard_Completed(object? sender, EventArgs e)
        {
            // Open MainWindow from DI container
            var mainWindow = App.ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();

            // Close the landing page
            Close();
        }
    }
}