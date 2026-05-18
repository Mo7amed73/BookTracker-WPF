using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace book_reading
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<BookModel> AllBooks { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            AllBooks = new ObservableCollection<BookModel>();

            RefreshLists();
        }

        
        private void RefreshLists()
        {
            lstReading.ItemsSource = AllBooks.Where(b => b.Status == BookStatus.Reading).ToList();
            lstToRead.ItemsSource = AllBooks.Where(b => b.Status == BookStatus.ToRead).ToList();
            lstFinished.ItemsSource = AllBooks.Where(b => b.Status == BookStatus.Finished).ToList();
        }

        
        private void btnAddBook_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtNewTitle.Text) && int.TryParse(txtNewPages.Text, out int pages))
            {
                BookModel newBook = new BookModel
                {
                    Title = txtNewTitle.Text,
                    TotalPages = pages,
                    CurrentPage = 0,
                    Status = BookStatus.ToRead,
                    Description = "Welcome to the introduction ."
                };

                AllBooks.Add(newBook);

                RefreshLists();

                txtNewTitle.Clear();
                txtNewPages.Clear();
            }
            else
            {
                MessageBox.Show("Check The name or number !!!");
            }
        }

        private void btnStartReading_Click(object sender, RoutedEventArgs e)
        {
            var selectedBook = (BookModel)lstToRead.SelectedItem;

            if (selectedBook != null)
            {
                selectedBook.Status = BookStatus.Reading; 
                RefreshLists(); 
            }
            else
            {
                MessageBox.Show("Choose the Book first !!! ");
            }
        }

        private void btnUpdateProgress_Click(object sender, RoutedEventArgs e)
        {
            var selectedBook = (BookModel)lstReading.SelectedItem;

            if (selectedBook != null)
            {
                ProgressWindow updateWin = new ProgressWindow(selectedBook);
                updateWin.ShowDialog();

                if (selectedBook.CurrentPage >= selectedBook.TotalPages)
                {
                    selectedBook.Status = BookStatus.Finished;
                }

                RefreshLists(); 
            }
            else
            {
                MessageBox.Show("Choose The Book first !!!");
            }
        }

        
        private void lst_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var list = (ListBox)sender;
            var selectedBook = (BookModel)list.SelectedItem;

            if (selectedBook != null)
            {
                BookDetailWindow detailWin = new BookDetailWindow(selectedBook);
                detailWin.ShowDialog();
            }
        }
        private void txtNewBook_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter || e.Key == Key.Return)
            {
                btnAddBook_Click(sender, e);
            }
        }
    }
}