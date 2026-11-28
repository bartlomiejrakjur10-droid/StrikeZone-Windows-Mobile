using Windows.Graphics.Display;
using Windows.System.Display;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml.Controls;

namespace StrikeZone
{
    public sealed partial class MainPage : Page
    {
        private readonly DisplayRequest keepAwake = new DisplayRequest();

        public MainPage()
        {
            this.InitializeComponent();
            DisplayInformation.AutoRotationPreferences = DisplayOrientations.Landscape;
            ApplicationView.GetForCurrentView().TryEnterFullScreenMode();
            keepAwake.RequestActive();
        }
    }
}
