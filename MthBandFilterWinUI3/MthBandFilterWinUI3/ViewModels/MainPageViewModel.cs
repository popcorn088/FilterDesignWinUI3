using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FilterDesign;
using MthBandFilterWinUI3.Services;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Reflection;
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
        public static decimal Max => 100;
        public static decimal Min => 1;
        public static decimal PortMin => 1;
        public static decimal PortMax => 65535;
        private decimal port = 3000;
        public decimal Port
        {
            get => port;
            set => SetProperty(ref port, value);
        }

        public string Version { get; }
        public AsyncRelayCommand SendCommand { get; }
        public MainPageViewModel(IMessageDialogService messageDialogService)
        {
            Version = typeof(App).Assembly
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                ?.InformationalVersion
                .Split('+')[0]!;
            this.messageDialogService = messageDialogService;
            SendCommand = new AsyncRelayCommand(SendCommandExecute);
        }

        private async Task SendCommandExecute()
        {
            MthBand mthBand;
            try
            {
                mthBand = MthBand.Design((int)Regularity, (int)NumberOfSubbands, (int)Delay, IsLinearPhase);
            }
            catch (Exception ex)
            {
                await messageDialogService.ShowDialogAsync("Error", ex.Message, "OK");
                return;
            }

            var coefsData = new CoefsData
            {
                NumCoefs = [.. mthBand.NumCoefs],
                DenCoefs = [],
            };            

            try
            {
                using var response = await WavlabFilterClient.SendCoefsAsync((int)Port, 10, coefsData);
            }
            catch (Exception ex)
            {
                await messageDialogService.ShowDialogAsync("Error", ex.Message, "OK");
            }
        }
    }
}
