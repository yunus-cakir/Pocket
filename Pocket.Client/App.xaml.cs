using System;
using Microsoft.Extensions.DependencyInjection;
using Pocket.Client.PageModels;

namespace Pocket.Client
{
    public partial class App : Application
    {
        private readonly IServiceProvider _services;
        private readonly AppShellModel _shellModel;
        private AppShell? _currentShell;

        public App(IServiceProvider services, AppShellModel shellModel)
        {
            InitializeComponent();
            AppShellModel.ApplyAccentColorResources(AppShellModel.GetSavedAccentColorHex());
            _services = services;
            _shellModel = shellModel;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            _currentShell?.Cleanup();
            ResetTransientUiFlags();

            // Always create a fresh AppShell per window so reopening the app after closing it
            // (even while RelayKeepAliveService keeps the OS process alive) starts on the Camera.
            var shell = _services.GetRequiredService<AppShell>();
            _currentShell = shell;

            var window = new Window(shell);
            window.Created += (_, _) => SetForegroundState(true);
            window.Activated += (_, _) => SetForegroundState(true);
            window.Resumed += (_, _) => SetForegroundState(true);
            window.Deactivated += (_, _) => SetForegroundState(false);
            window.Stopped += (_, _) => SetForegroundState(false);
            window.Destroying += (_, _) =>
            {
                SetForegroundState(false);
                ResetTransientUiFlags();
                shell.Cleanup();
                if (ReferenceEquals(_currentShell, shell))
                {
                    _currentShell = null;
                }
            };
            return window;
        }

        private void SetForegroundState(bool isForeground)
        {
            _shellModel.IsAppInForeground = isForeground;
        }

        private void ResetTransientUiFlags()
        {
            _shellModel.IsInDmWindow = false;
            _shellModel.ActiveDmFriendId = null;
            _shellModel.IsViewingHistory = false;
        }
    }
}