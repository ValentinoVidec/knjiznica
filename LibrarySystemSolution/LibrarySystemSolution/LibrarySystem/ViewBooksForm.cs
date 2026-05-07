namespace LibrarySystem
{
    public class ViewBooksForm : Form
    {
        private DataGridView dgvBooks = new DataGridView();

        public ViewBooksForm()
        {
            Text = "Pregled knjiga";
            Width = 700;
            Height = 400;
            StartPosition = FormStartPosition.CenterScreen;

            dgvBooks.Dock = DockStyle.Fill;
            dgvBooks.ReadOnly = true;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Controls.Add(dgvBooks);

            Load += ViewBooksForm_Load;
        }

        private void ViewBooksForm_Load(object? sender, EventArgs e)
        {
            dgvBooks.DataSource = LibraryStorage.LoadBooks();
        }
    }
}