using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FilterDesign;
using WavlabFilterWinUI3Lib;

namespace ButterworthFilterWinUI3.ViewModels
{
    /// <summary>
    /// Sample ViewModel using CommunityToolkit.Mvvm source generators.
    /// Uses <see cref="ObservableProperty"/> for change notification and
    /// <see cref="RelayCommand"/> for command binding.
    /// </summary>
    public partial class MainPageViewModel : ObservableObject
    {
        private double fl = 0.2;
        public double Fl
        {
            get => fl;
            set => SetProperty(ref fl, value);
        }

        public double fr = 0.3;
        public double Fr
        {
            get => fr;
            set => SetProperty(ref fr, value);
        }

        public AsyncRelayCommand SendCommand { get; }
        public MainPageViewModel()
        {
            SendCommand = new AsyncRelayCommand(SendCommandExecuteAsync);
        }

        private async Task SendCommandExecuteAsync()
        {
            var butterworth = Butterworth.Design(Fl, Fr);

            var coefsData = new CoefsData
            {
                NumCoefs = butterworth.NumCoefs.ToArray(),
                DenCoefs = butterworth.DenCoefs.ToArray(),
            };

            await WavlabFilterClient.SendCoefsAsync(3000, 10, coefsData);
        }
    }
}
