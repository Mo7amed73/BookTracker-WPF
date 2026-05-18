using System.Windows;

namespace book_reading
{
    public partial class BookDetailWindow : Window
    {
        public BookDetailWindow(BookModel book)
        {
            InitializeComponent();

            this.DataContext = book;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}