using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MVVMSample.viewmodel
{
    internal class MainWindowViewModel : ViewModelBase
    {
        public string Name { get => GetProperty<string>(); set => SetProperty(value); }
        public Item? SelectedItem { get => GetProperty<Item?>(); set => SetProperty(value); }
        public ObservableCollection<Item> ItemList { get; set; } = new ObservableCollection<Item>();

        public ICommand DecideButtonCommand { get; }

        public MainWindowViewModel()
        {
            DecideButtonCommand = new CommandBase(_ => OnDecideButtonPushed());
        }

        private void OnDecideButtonPushed()
        {
            Name = "HOGE";
            ItemList.Add(new Item() { Item0 = "item0" });
        }
    }
}
