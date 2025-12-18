using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SaratovRoutes.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AdminTabbedPageFlyout : ContentPage
    {
        public ListView ListView;

        public AdminTabbedPageFlyout()
        {
            InitializeComponent();

            BindingContext = new AdminTabbedPageFlyoutViewModel();
            ListView = MenuItemsListView;
        }

        private class AdminTabbedPageFlyoutViewModel : INotifyPropertyChanged
        {
            public ObservableCollection<AdminTabbedPageFlyoutMenuItem> MenuItems { get; set; }

            public AdminTabbedPageFlyoutViewModel()
            {
                MenuItems = new ObservableCollection<AdminTabbedPageFlyoutMenuItem>(new[]
                {
                    new AdminTabbedPageFlyoutMenuItem { Id = 0, Title = "Page 1" },
                    new AdminTabbedPageFlyoutMenuItem { Id = 1, Title = "Page 2" },
                    new AdminTabbedPageFlyoutMenuItem { Id = 2, Title = "Page 3" },
                    new AdminTabbedPageFlyoutMenuItem { Id = 3, Title = "Page 4" },
                    new AdminTabbedPageFlyoutMenuItem { Id = 4, Title = "Page 5" },
                });
            }

            #region INotifyPropertyChanged Implementation
            public event PropertyChangedEventHandler PropertyChanged;
            void OnPropertyChanged([CallerMemberName] string propertyName = "")
            {
                if (PropertyChanged == null)
                    return;

                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
            #endregion
        }
    }
}