using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FilterDesign;
using MthBandFilterWinUI3.Services;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using WavlabFilterWinUI3Lib;

namespace MthBandFilterWinUI3.ViewModels
{
    /// <summary>
    /// Sample ViewModel using CommunityToolkit.Mvvm source generators.
    /// Uses <see cref="ObservableProperty"/> for change notification and
    /// <see cref="RelayCommand"/> for command binding.
    /// </summary>
    public partial class MainPageViewModel : ObservableObject
    {
        readonly IMessageDialogService messageDialogService;
        private decimal _numberOfSubbands = 4;
        public decimal NumberOfSubbands
        {
            get => _numberOfSubbands;
            set => SetProperty(ref _numberOfSubbands, value);
        }

        private decimal _regularity = 3;
        public decimal Regularity
        {
            get => _regularity;
            set => SetProperty(ref _regularity, value);
        }

        private bool _isLinearPhase = false;
        public bool IsLinearPhase
        {
            get => _isLinearPhase;
            set => SetProperty(ref _isLinearPhase, value);
        }

        private decimal _delay = 3;
        public decimal Delay
        {
            get => _delay;
            set => SetProperty(ref _delay, value);
        }

        public AsyncRelayCommand SendCommand { get; }
        public MainPageViewModel(IMessageDialogService messageDialogService)
        {
            this.messageDialogService = messageDialogService;
            SendCommand = new AsyncRelayCommand(SendCommandExecute);
        }

        public decimal Max => 100;
        public decimal Min => 1;

        private async Task SendCommandExecute()
        {
            var mthband = MthBand.Design((int)NumberOfSubbands, (int)Regularity, (int)Delay, IsLinearPhase);

            var coefsData = new CoefsData
            {
                NumCoefs = mthband.NumCoefs.ToArray(),
                DenCoefs = Array.Empty<double>(),
            };            

            try
            {
                using var response = await WavlabFilterClient.SendCoefsAsync(3000, 10, coefsData);
            }
            catch (Exception ex)
            {
                await messageDialogService.ShowDialogAsync("Error", ex.Message, "OK");
            }
        }
    }
}
