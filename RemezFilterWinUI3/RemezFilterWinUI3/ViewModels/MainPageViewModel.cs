using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Reflection;

namespace RemezFilterWinUI3.ViewModels
{
    /// <summary>
    /// Sample ViewModel using CommunityToolkit.Mvvm source generators.
    /// Uses <see cref="ObservableProperty"/> for change notification and
    /// <see cref="RelayCommand"/> for command binding.
    /// </summary>
    public partial class MainPageViewModel : ObservableObject
    {
        private double _passbandEdgeFrequency = 0.2;
        public double PassbandEdgeFrequency
        {
            get => _passbandEdgeFrequency;
            set => SetProperty(ref _passbandEdgeFrequency, value);
        }

        private double _stopbandEdgeFrequency = 0.3;
        public double StopbandEdgeFrequency
        {
            get => _stopbandEdgeFrequency;
            set => SetProperty(ref _stopbandEdgeFrequency, value);
        }

        private decimal _delay = 10;
        public decimal Delay
        {
            get => _delay;
            set => SetProperty(ref _delay, value);
        }

        private double _brentRelativeTolerance = 1E-5;
        public double BrentRelativeTolerance
        {
            get => _brentRelativeTolerance;
            set => SetProperty(ref _brentRelativeTolerance, value);
        }

        private double _brentAbsoluteTolerance = 1E-8;
        public double BrentAbsoluteTolerance
        {
            get => _brentAbsoluteTolerance;
            set => SetProperty(ref _brentAbsoluteTolerance, value);
        }

        private decimal _brentMaxIteration = 100;
        public decimal BrentMaxIteration
        {
            get => _brentMaxIteration;
            set => SetProperty(ref _brentMaxIteration, value);
        }

        private double _remezTolerance = 1E-9;
        public double RemezTolerance
        {
            get => _remezTolerance;
            set => SetProperty(ref _remezTolerance, value);
        }

        private decimal _remezMaxIteration = 100;
        public decimal RemezMaxIteration
        {
            get => _remezMaxIteration;
            set => SetProperty(ref _remezMaxIteration, value);
        }

        private string _resultMessage = string.Empty;
        public string ResultMessage
        {
            get => _resultMessage;
            set => SetProperty(ref _resultMessage, value);
        }

        private string version = string.Empty;
        public string Version
        {
            get => version;
            set => SetProperty(ref version, value);
        }

        private decimal port = 3000;
        public decimal Port
        {
            get => port;
            set => SetProperty(ref port, value);
        }

        public static decimal PortMin => 1;
        public static decimal PortMax => 65535;

        public AsyncRelayCommand SendCommand { get; private set; }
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
            var response = FilterDesign.Remez.Design(PassbandEdgeFrequency, StopbandEdgeFrequency, (int)Delay, (int)(2 * Delay + 1), BrentRelativeTolerance, BrentAbsoluteTolerance, RemezTolerance, (int)BrentMaxIteration, (int)RemezMaxIteration);
            var sendCoefs = new double[2 * response.Coefs.Count - 1];
            for (int i = 0; i < response.Coefs.Count - 1; i++)
            {
                sendCoefs[i] = response.Coefs[response.Coefs.Count - 1 - i] / 2.0;
                sendCoefs[sendCoefs.Length - 1 - i] = sendCoefs[i];
            }
            sendCoefs[response.Coefs.Count - 1] = response.Coefs[0];

            ResultMessage = response.Cause.ToString();

            await WavlabFilterWinUI3Lib.WavlabFilterClient.SendCoefsAsync(3000, 10,
                new WavlabFilterWinUI3Lib.CoefsData
                {
                    NumCoefs = sendCoefs,
                    DenCoefs = new double[0],
                });
        }
    }
}
