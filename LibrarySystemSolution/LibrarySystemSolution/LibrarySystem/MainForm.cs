namespace LibrarySystem
{
    public class MainForm : Form
    {
        private Button btnAdd = new Button();
        private Button btnView = new Button();
        private Button btnDelete = new Button();

        public MainForm()
        {
            Text = "Library System";
            Width = 400;
            Height = 250;
            StartPosition = FormStartPosition.CenterScreen;

            btnAdd.Text = "Unos knjige";
            btnAdd.Width = 200;
            btnAdd.Top = 30;
            btnAdd.Left = 90;

            btnView.Text = "Pregled knjiga";
            btnView.Width = 200;
            btnView.Top = 80;
            btnView.Left = 90;

            btnDelete.Text = "Brisanje knjiga";
            btnDelete.Width = 200;
            btnDelete.Top = 130;
            btnDelete.Left = 90;

            btnAdd.Click += (s, e) => new AddBookForm().ShowDialog();
            btnView.Click += (s, e) => new ViewBooksForm().ShowDialog();
            btnDelete.Click += (s, e) => new DeleteBookForm().ShowDialog();

            Controls.Add(btnAdd);
            Controls.Add(btnView);
            Controls.Add(btnDelete);
        }
    }
}