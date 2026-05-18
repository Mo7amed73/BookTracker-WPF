using System.Windows;

namespace book_reading 
{
    public partial class ProgressWindow : Window
    {
        
        public ProgressWindow(BookModel book)
        {
            InitializeComponent();

            this.DataContext = book;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}