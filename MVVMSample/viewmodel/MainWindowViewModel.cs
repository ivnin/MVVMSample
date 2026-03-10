using MVVMSample.viewmodel;
using System.Windows.Input;

namespace MVVMSample
{
    internal class MainWindowViewModel : ViewModelBase
    {
        public string Name { get => GetProperty<string>(); set => SetProperty(value); }

        public ICommand DecideButtonCommand { get; }

        public MainWindowViewModel()
        {
            DecideButtonCommand = new CommandBase(_ => OnDecideButtonPushed());
        }

        private void OnDecideButtonPushed()
        {
            Name = "HOGE";
        }
    }
}
