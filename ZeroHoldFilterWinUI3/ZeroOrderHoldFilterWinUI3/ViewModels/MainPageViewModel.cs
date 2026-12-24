using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FilterDesign;
using Microsoft.UI.Xaml.Controls;
using System.Reflection;
using WavlabFilterWinUI3Lib;
using Windows.UI.Popups;

namespace ZeroHoldFilterWinUI3.ViewModels
{
    /// <summary>
    /// Sample ViewModel using CommunityToolkit.Mvvm source generators.
    /// Uses <see cref="ObservableProperty"/> for change notification and
    /// <see cref="RelayCommand"/> for command binding.
    /// </summary>
    public partial class MainPageViewModel : ObservableObject
    {
        private decimal division = 5;
        public decimal Division
        {
            get => division;
            set => SetProperty(ref division, value);
        }
        public static decimal Min => 2;
        public static decimal Max => 50;
        public static decimal PortMin => 1;
        public static decimal PortMax => 65535;
        private decimal port = 3000;
        public string Version { get; }
        public decimal Port
        {
            get => port;
            set => SetProperty(ref port, value);
        }
        public AsyncRelayCommand SendCommand { get; }
        public MainPageViewModel()
        {
            Version = typeof(App).Assembly
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                ?.InformationalVersion
                .Split('+')[0]!;
            SendCommand = new AsyncRelayCommand(SendCommandExecute);
        }
        

        private async Task SendCommandExecute()
        {
            var zeroHold = ZeroOrderHold.Design((int)Division);

            var coefsData = new CoefsData
            {
                NumCoefs = new double[zeroHold.NumCoefs.Count],
                DenCoefs = []
            };
            for (int i = 0; i < zeroHold.NumCoefs.Count; i++)
            {
                coefsData.NumCoefs[i] = zeroHold.NumCoefs[i];
            }

            try
            {
                await WavlabFilterClient.SendCoefsAsync((int)Port, 10, coefsData);
            }
            catch (Exception ex)
            {
                var contentDialog = new ContentDialog
                {
                    XamlRoot = App.Window.Content?.XamlRoot,
                    Content = new ScrollViewer
                    {
                        Width = 300,
                        MaxHeight = 150,
                        Content = new TextBlock
                        {
                            TextWrapping = Microsoft.UI.Xaml.TextWrapping.Wrap,
                            Text = ex.Message
                        },
                    },
                    CloseButtonText = "OK",
                };
                await contentDialog.ShowAsync();
            }
        }
    }
}
