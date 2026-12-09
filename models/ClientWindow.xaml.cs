using System.Collections.Generic;
using System.Windows;
using практика24.models;

namespace практика24
{
    public partial class ClientWindow : Window
    {
        public ClientWindow()
        {
            InitializeComponent();

            List<Book> books = new List<Book>();

            books.Add(new Book("Мастер и Маргарита", "Михаил Булгаков", "Роман"));
            books.Add(new Book("Преступление и наказание", "Фёдор Достоевский", "Роман"));
            books.Add(new Book("Гарри Поттер", "Джоан Роулинг", "Фэнтези"));
            books.Add(new Book("Война и мир", "Лев Толстой", "Роман"));

            foreach (Book book in books)
            {
                listBooks.Items.Add(book.ToString());
            }
        }
    }
}
