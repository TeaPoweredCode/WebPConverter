using WebPFileConverter;

namespace WebPConverterWindowsApp
{
    public partial class MainForm : Form
    {
        private Size StartSize = new Size(348, 500);
        private Size ShowLogSize = new Size(1000, 500);

        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Size = StartSize;
        }

        private void DropZone_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.All;
        }

        private void DropZone_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            List<string> images = files.Where(file => WebPConverter.AllowedFormats.Contains(Path.GetExtension(file))).ToList();

            if (images.Count > 0)
            {
                int quality = Convert.ToInt32(Math.Round(QualityNumericUpDown.Value, 0));
                bool deleteAfter = DeleteAfter_checkBox.Checked;
                WebPConverter.ConverterFiles(images, quality, deleteAfter, Log);
            }
        }

        private void ShowLogButton_Click(object sender, EventArgs e)
        {
            if (ShowLogButton.Text == "Show Logs")
            {
                this.Size = ShowLogSize;
                ShowLogButton.Text = "Hide Logs";
            }
            else
            {
                ShowLogSize = this.Size;
                this.Size = StartSize;
                ShowLogButton.Text = "Show Logs";
            }
        }

        private void Log(string message)
        {
            LogTextBox.Text += message + Environment.NewLine;
        }
    }
}
