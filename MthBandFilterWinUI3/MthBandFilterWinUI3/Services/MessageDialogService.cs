using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Text;

namespace MthBandFilterWinUI3.Services
{
    public interface IMessageDialogService
    {
        public ContentDialog ContentDialog { get; }
        Task ShowDialogAsync(string title, string message, string closeButton);
    }
    public class MessageDialogService : IMessageDialogService
    {
        //private readonly ContentDialog contentDialog;
        public ContentDialog ContentDialog { get; } = new ContentDialog();
        public async Task ShowDialogAsync(string title, string message, string closeButtonText)
        {
            ContentDialog.Title = title;
            ContentDialog.XamlRoot = App.Window.Content.XamlRoot;
            ContentDialog.Content = message;
            ContentDialog.CloseButtonText = closeButtonText;
            await ContentDialog.ShowAsync();
        }
    }
}
