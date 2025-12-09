namespace LabWork23
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            string message = $"Добро пожаловать! \nТекущие дата и время: {DateTime.Now}";
            MessageBox.Show(message, "Приветствие", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы действительно хотите закрыть приложение?", "Закрытие", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void buttonTask2_Click(object sender, EventArgs e)
        {
            TemplateForm form = new TemplateForm();
            form.ShowDialog();
        }

        private void buttonTask3_Click(object sender, EventArgs e)
        {
            Task3Form f3 = new Task3Form();
            f3.ShowDialog();
        }

        private void buttonTask4_Click(object sender, EventArgs e)
        {
            Task4Form f4 = new Task4Form();
            f4.ShowDialog();
        }
    }
}
