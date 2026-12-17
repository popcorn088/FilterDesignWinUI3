using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FilterDesign;
using WavlabFilterWinUI3Lib;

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

        public AsyncRelayCommand SendCommand { get; }
        public MainPageViewModel()
        {
            SendCommand = new AsyncRelayCommand(SendCommandExecute);
        }

        private async Task SendCommandExecute()
        {
            var zeroHold = ZeroHold.Design((int)Division);

            var coefsData = new CoefsData();
            coefsData.NumCoefs = new double[zeroHold.NumCoefs.Count];
            coefsData.DenCoefs = Array.Empty<double>();
            for (int i = 0; i < zeroHold.NumCoefs.Count; i++)
            {
                coefsData.NumCoefs[i] = zeroHold.NumCoefs[i];
            }

            await WavlabFilterClient.SendCoefsAsync(3000, 10, coefsData);
        }
    }
}
