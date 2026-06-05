using System.Windows;
using System.Windows.Input;

namespace WpfCommander.Views
{
    public partial class NewFolderDialog : Window
    {
        public string FolderName { get; private set; }

        public NewFolderDialog()
        {
            InitializeComponent();
            Loaded += (s, e) => FolderNameBox.Focus();
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            FolderName = FolderNameBox.Text.Trim();
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void FolderNameBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                BtnCreate_Click(sender, e);
        }
    }
}
