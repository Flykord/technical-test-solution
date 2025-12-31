using System.Windows;
using ui.Services;
using ui.Views;

namespace ui.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private string _sampleText = "Hello from ViewModel";
        private readonly UserView _userView = new UserView();
        private ViewModelBase _selectedSubMenu;
        private readonly UserViewModel _userViewModel;
        private readonly ReportViewModel _reportViewModel;
        private readonly IDialogService _dialogService;
        public string SampleText
        {
            get => _sampleText;
            set
            {
                _sampleText = value;
                OnPropertyChanged();
            }
        }

        public ViewModelBase SelectedSubMenu
        {
            get => _selectedSubMenu;
            set
            {
                _selectedSubMenu = value;
                OnPropertyChanged(nameof(SelectedSubMenu));
            }
        }

        public MainWindowViewModel( UserViewModel userViewModel,
                                    ReportViewModel reportViewModel,
                                    IDialogService dialogService)
        {
            _userViewModel = userViewModel;
            _reportViewModel = reportViewModel;
            _dialogService = dialogService;

            SelectedSubMenu = _userViewModel;
        }


        public RelayCommand SampleCommand => new RelayCommand(() =>
        {
            MessageBox.Show("Command executed!");
        });

        public RelayCommand ShowUserMenuCommand => new RelayCommand(() =>
        {
            SetUserMenu();
        });

        public RelayCommand ShowReportMenuCommand => new RelayCommand(() =>
        {
            SetReportMenu();
        });
        private void SetUserMenu()
        {
            SelectedSubMenu = _userViewModel;
        }

        private void SetReportMenu()
        {
            SelectedSubMenu = _reportViewModel;
        }
    }

}
