namespace LibrarySystem
{
    public class DeleteBookForm : Form
    {
        private ListBox lstBooks = new ListBox();
        private Button btnDelete = new Button();
        private List<Book> books = new List<Book>();

        public DeleteBookForm()
        {
            Text = "Brisanje knjiga";
            Width = 500;
            Height = 400;
            StartPosition = FormStartPosition.CenterScreen;

            lstBooks.Left = 20;
            lstBooks.Top = 20;
            lstBooks.Width = 430;
            lstBooks.Height = 250;

            btnDelete.Text = "Obriši odabranu knjigu";
            btnDelete.Left = 120;
            btnDelete.Top = 300;
            btnDelete.Width = 220;

            btnDelete.Click += DeleteBook;

            Controls.Add(lstBooks);
            Controls.Add(btnDelete);

            Load += DeleteBookForm_Load;
        }

        private void DeleteBookForm_Load(object? sender, EventArgs e)
        {
            RefreshBooks();
        }

        private void RefreshBooks()
        {
            books = LibraryStorage.LoadBooks();

            lstBooks.Items.Clear();

            foreach (var book in books)
            {
                lstBooks.Items.Add($"{book.Title} - {book.Author} ({book.ISBN})");
            }
        }

        private void DeleteBook(object? sender, EventArgs e)
        {
            int selectedIndex = lstBooks.SelectedIndex;

            if (selectedIndex == -1)
            {
                MessageBox.Show("Odaberi knjigu za brisanje.");
                return;
            }

            books.RemoveAt(selectedIndex);
            LibraryStorage.SaveBooks(books);

            MessageBox.Show("Knjiga obrisana.");

            RefreshBooks();
        }
    }
}