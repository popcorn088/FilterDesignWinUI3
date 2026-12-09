using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FilterDesign;
using WavlabFilterWinUI3Lib;

namespace LSMFilterWinUI3.ViewModels
{
    public class MainPageViewModel : ObservableObject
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
        
        public AsyncRelayCommand SendCommand { get; }
        public MainPageViewModel()
        {
            SendCommand = new AsyncRelayCommand(SendCommandExecute);
        }

        private async Task SendCommandExecute()
        {
            var lsm = LSM.Design(Fp, Fs, (int)Delay, (int)Length);

            var coefsData = new CoefsData();
            coefsData.NumCoefs = new double[lsm.NumCoefs.Count];
            for (int i = 0; i < coefsData.NumCoefs.Length; i++)
            {
                coefsData.NumCoefs[i] = lsm.NumCoefs[i];
            }
            coefsData.DenCoefs = new double[0];

            await WavlabFilterClient.SendCoefsAsync(3000, 60, coefsData);
        }
    }
}
