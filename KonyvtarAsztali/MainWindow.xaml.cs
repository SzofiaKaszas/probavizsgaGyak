using MySqlConnector;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KonyvtarAsztali
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<Book> Books = new List<Book>();
        public MainWindow()
        {
            InitializeComponent();
            LoadBooks();
        }

        public void LoadBooks()
        {
            try
            {
                var stat = new Statistics();
                Books = stat.books;
                BooksDataGrid.ItemsSource = Books;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                Application.Current.Shutdown();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (BooksDataGrid.SelectedItem is not Book selected)
            {
                MessageBox.Show("Nincs kiválasztva könyv!");
                return;
            }

            var confirm = MessageBox.Show(
                "Biztos szeretné e törölni a kiválasztott kurzust?",
                "Megerősítés",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            if (confirm == MessageBoxResult.No)
            {
                return;
            }

            try
            {
                DeleteBook(selected.Id);
                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        public bool DeleteBook(long id)
        {
            string connectionString = "Server=localhost;Port=3306;Database=books;User Id=root;Password=;";
            var conn = new MySqlConnection(connectionString);
            conn.Open();

            string sql = "DELETE FROM rentals WHERE book_id = @book_id;";
            var cmd1 = new MySqlCommand(sql, conn);
            cmd1.Parameters.AddWithValue("@book_id", id);
            cmd1.ExecuteNonQuery();

            string query = "DELETE FROM books WHERE id = @id";
            var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            var affected = cmd.ExecuteNonQuery();

            return affected == 1;
        }
    }
}