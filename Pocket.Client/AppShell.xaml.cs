using System.Collections.Generic;
using Pocket.Client.PageModels;
using Pocket.Client.Pages;
using Microsoft.Maui.Controls;

namespace Pocket.Client
{
    public partial class AppShell : Shell
    {
        private static bool _routesRegistered;
        private bool _isCleanedUp;

        public AppShell(AppShellModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;

            if (!_routesRegistered)
            {
                Routing.RegisterRoute(nameof(DmListPage), typeof(DmListPage));
                Routing.RegisterRoute(nameof(DmPage), typeof(DmPage));
                _routesRegistered = true;
            }
        }

        public void Cleanup()
        {
            if (_isCleanedUp)
                return;
            _isCleanedUp = true;

            var visited = new HashSet<Page>();

            void CleanupPage(Page? page)
            {
                if (page == null || !visited.Add(page))
                    return;

                if (page is CameraPage cameraPage)
                    cameraPage.Cleanup();
                else if (page is DmPage dmPage)
                    dmPage.Cleanup();
            }

            CleanupPage(CurrentPage);

            if (Items != null)
            {
                foreach (var shellItem in Items)
                {
                    if (shellItem?.Items == null)
                        continue;
                    foreach (var section in shellItem.Items)
                    {
                        if (section?.Items == null)
                            continue;
                        foreach (var content in section.Items)
                        {
                            if (content is IShellContentController controller)
                                CleanupPage(controller.Page);
                        }
                    }
                }
            }

            if (Navigation?.NavigationStack != null)
            {
                foreach (var page in Navigation.NavigationStack)
                    CleanupPage(page);
            }

            if (Navigation?.ModalStack != null)
            {
                foreach (var page in Navigation.ModalStack)
                    CleanupPage(page);
            }
        }
    }
}
