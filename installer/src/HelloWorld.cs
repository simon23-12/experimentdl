using System;
using System.Windows.Forms;
using System.Drawing;

namespace HelloWorldApp
{
    public class PressKeyWindow : Form
    {
        private Label instructionLabel;

        public PressKeyWindow()
        {
            // Window setup
            this.Text = "Hello World Program";
            this.Size = new Size(400, 200);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 248, 255);

            // Create instruction label
            instructionLabel = new Label();
            instructionLabel.Text = "Press B";
            instructionLabel.Font = new Font("Arial", 24, FontStyle.Bold);
            instructionLabel.ForeColor = Color.FromArgb(25, 25, 112);
            instructionLabel.AutoSize = false;
            instructionLabel.TextAlign = ContentAlignment.MiddleCenter;
            instructionLabel.Dock = DockStyle.Fill;

            this.Controls.Add(instructionLabel);

            // Register key press event
            this.KeyPreview = true;
            this.KeyPress += new KeyPressEventHandler(OnKeyPress);
        }

        private void OnKeyPress(object sender, KeyPressEventArgs e)
        {
            // Check if 'B' or 'b' was pressed
            if (e.KeyChar == 'B' || e.KeyChar == 'b')
            {
                ShowHelloWorld();
            }
        }

        private void ShowHelloWorld()
        {
            // Create a new window for "Hello World"
            Form helloForm = new Form();
            helloForm.Text = "Message";
            helloForm.Size = new Size(350, 150);
            helloForm.StartPosition = FormStartPosition.CenterScreen;
            helloForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            helloForm.MaximizeBox = false;
            helloForm.MinimizeBox = false;
            helloForm.BackColor = Color.FromArgb(255, 250, 240);

            Label helloLabel = new Label();
            helloLabel.Text = "Hello World";
            helloLabel.Font = new Font("Arial", 28, FontStyle.Bold);
            helloLabel.ForeColor = Color.FromArgb(0, 128, 0);
            helloLabel.AutoSize = false;
            helloLabel.TextAlign = ContentAlignment.MiddleCenter;
            helloLabel.Dock = DockStyle.Fill;

            helloForm.Controls.Add(helloLabel);
            helloForm.ShowDialog();
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new PressKeyWindow());
        }
    }
}
