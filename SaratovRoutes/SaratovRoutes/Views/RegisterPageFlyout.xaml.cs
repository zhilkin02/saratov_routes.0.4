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
    public partial class RegisterPageFlyout : ContentPage
    {
        public ListView ListView;

        public RegisterPageFlyout()
        {
            InitializeComponent();

            BindingContext = new RegisterPageFlyoutViewModel();
            ListView = MenuItemsListView;
        }

        private class RegisterPageFlyoutViewModel : INotifyPropertyChanged
        {
            public ObservableCollection<RegisterPageFlyoutMenuItem> MenuItems { get; set; }

            public RegisterPageFlyoutViewModel()
            {
                MenuItems = new ObservableCollection<RegisterPageFlyoutMenuItem>(new[]
                {
                    new RegisterPageFlyoutMenuItem { Id = 0, Title = "Page 1" },
                    new RegisterPageFlyoutMenuItem { Id = 1, Title = "Page 2" },
                    new RegisterPageFlyoutMenuItem { Id = 2, Title = "Page 3" },
                    new RegisterPageFlyoutMenuItem { Id = 3, Title = "Page 4" },
                    new RegisterPageFlyoutMenuItem { Id = 4, Title = "Page 5" },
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