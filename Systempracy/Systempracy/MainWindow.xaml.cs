using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Systempracy.Services;
using Systempracy.ViewModels;

namespace Systempracy
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _vm;

        public MainWindow()
        {
            InitializeComponent();

            var storagePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Systempracy", "projects.json");
            Directory.CreateDirectory(Path.GetDirectoryName(storagePath) ?? ".");
            var repo = new JsonRepository(storagePath);
            _vm = new MainViewModel(repo);
            DataContext = _vm;

            Loaded += async (_, __) => await _vm.LoadAsync();
        }

        private void StageSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox cb && cb.SelectedItem is ComboBoxItem item)
            {
                _vm.ChangeStageCommand.Execute(item.Content.ToString());
            }
        }
    }
}