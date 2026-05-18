using System;
using System.ComponentModel;

namespace book_reading
{
    // تعريف حالات الكتاب (بقرأه، ناوي أقرأه، خلصته)
    public enum BookStatus { Reading, ToRead, Finished }

    public class BookModel : INotifyPropertyChanged
    {
        public string Title { get; set; }        // عنوان الكتاب
        public string Description { get; set; }  // وصف الكتاب (للفورم التالتة)
        public int TotalPages { get; set; }      // إجمالي الصفحات

        private int _currentPage;
        public int CurrentPage
        {
            get => _currentPage;
            set
            {
                _currentPage = value;
                // السطر ده هو اللي بيخلي الفورم الأولى تحس بالتغيير لما تحرك السلايدر
                OnPropertyChanged(nameof(CurrentPage));
            }
        }

        public BookStatus Status { get; set; }   // حالة الكتاب الحالية

        // الجزء ده مسؤول عن إرسال تنبيه للواجهة (UI) إن البيانات اتغيرت
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}