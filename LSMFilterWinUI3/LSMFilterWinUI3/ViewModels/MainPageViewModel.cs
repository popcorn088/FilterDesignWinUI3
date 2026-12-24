using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FilterDesign;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using WavlabFilterWinUI3Lib;

namespace LSMFilterWinUI3.ViewModels
{
    public partial class MainPageViewModel : ObservableObject
    {
        public decimal Mininum { get; } = 0m;
        public decimal Maximum { get; } = 99m;
        private double _fp = 0.1;
        public double Fp
        {
            get => _fp;
            set => SetProperty(ref _fp, value);
        }

        private double _fs = 0.2;
        public double Fs
        {
            get => _fs;
            set => SetProperty(ref _fs, value);
        }

        private decimal _delay = 10m;
        public decimal Delay
        {
            get => _delay;
            set => SetProperty(ref _delay, value);
        }

        private decimal _length = 21m;
        public decimal Length
        {
            get => _length;
            set => SetProperty(ref _length, value);
        }
        public static decimal PortMin => 1;
        public static decimal PortMax => 65535;
        private decimal port = 3000;
        public decimal Port
        {
            get => port;
            set => SetProperty(ref port, value);
        }
        private string version = string.Empty;
        public string Version
        {
            get => version;
            set => SetProperty(ref version, value);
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
            var lsm = LSM.Design(Fp, Fs, (int)Delay, (int)Length);

            var coefsData = new CoefsData
            {
                NumCoefs = new double[lsm.NumCoefs.Count]
            };
            for (int i = 0; i < coefsData.NumCoefs.Length; i++)
            {
                coefsData.NumCoefs[i] = lsm.NumCoefs[i];
            }
            coefsData.DenCoefs = [];

            try
            {
                await WavlabFilterClient.SendCoefsAsync((int)Port, 60, coefsData);
            }
            catch (Exception ex)
            {
                var contentDiloag = new ContentDialog
                {
                    Title = "Error",
                    XamlRoot = App.Window.Content.XamlRoot,
                    Content = ex.Message,
                    CloseButtonText = "OK",
                };
                await contentDiloag.ShowAsync();
            }
        }
    }
}
