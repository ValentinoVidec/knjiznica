namespace LibrarySystem
{
    public class AddBookForm : Form
    {
        private TextBox txtTitle = new TextBox();
        private TextBox txtAuthor = new TextBox();
        private TextBox txtISBN = new TextBox();
        private Button btnSave = new Button();

        public AddBookForm()
        {
            Text = "Unos knjige";
            Width = 400;
            Height = 300;
            StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label() { Text = "Naslov:", Left = 20, Top = 30, Width = 100 };
            Label lblAuthor = new Label() { Text = "Autor:", Left = 20, Top = 80, Width = 100 };
            Label lblISBN = new Label() { Text = "ISBN:", Left = 20, Top = 130, Width = 100 };

            txtTitle.Left = 120;
            txtTitle.Top = 30;
            txtTitle.Width = 200;

            txtAuthor.Left = 120;
            txtAuthor.Top = 80;
            txtAuthor.Width = 200;

            txtISBN.Left = 120;
            txtISBN.Top = 130;
            txtISBN.Width = 200;

            btnSave.Text = "Spremi";
            btnSave.Left = 120;
            btnSave.Top = 190;
            btnSave.Width = 120;

            btnSave.Click += SaveBook;

            Controls.Add(lblTitle);
            Controls.Add(lblAuthor);
            Controls.Add(lblISBN);
            Controls.Add(txtTitle);
            Controls.Add(txtAuthor);
            Controls.Add(txtISBN);
            Controls.Add(btnSave);
        }

        private void SaveBook(object? sender, EventArgs e)
        {
            var books = LibraryStorage.LoadBooks();

            books.Add(new Book
            {
                Title = txtTitle.Text,
                Author = txtAuthor.Text,
                ISBN = txtISBN.Text
            });

            LibraryStorage.SaveBooks(books);

            MessageBox.Show("Knjiga uspješno spremljena!");

            txtTitle.Clear();
            txtAuthor.Clear();
            txtISBN.Clear();
        }
    }
}