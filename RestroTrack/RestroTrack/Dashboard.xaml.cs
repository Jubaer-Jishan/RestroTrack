using System.Windows;

namespace RestroTrack
{
    public partial class Dashboard : Window
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void TableButton_Click(object sender, RoutedEventArgs e)
        {
            // Which table clicked
            var button = sender as System.Windows.Controls.Button;
            string tableNo = button.Content.ToString();

            MessageBox.Show($"Table {tableNo} clicked!", "Table Clicked", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
