using System.Windows;

namespace ui.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private string _sampleText = "Hello from ViewModel";

        public string SampleText
        {
            get => _sampleText;
            set
            {
                _sampleText = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand SampleCommand => new RelayCommand(() =>
        {
            MessageBox.Show("Command executed!");
        });
    }
}
