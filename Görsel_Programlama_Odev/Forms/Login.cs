using Microsoft.Data.SqlClient;
using Görsel_Programlama_Odev.Models;
using Görsel_Programlama_Odev.Forms;

namespace Görsel_Programlama_Odev
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint, true);
            this.UpdateStyles();
            this.ResizeBegin += Form1_ResizeBegin;
            this.ResizeEnd += Form1_ResizeEnd;
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel2.BackColor = Color.Transparent;
            tableLayoutPanel3.BackColor = Color.Transparent;
        }

        public void Form1_ResizeBegin(object? sender, EventArgs e)
        {
            this.SuspendLayout();
        }
        public void Form1_ResizeEnd(object? sender, EventArgs e)
        {
            this.ResumeLayout(true);
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
            tableLayoutPanel1.Dock = DockStyle.Fill;
        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {
            tableLayoutPanel2.Dock = DockStyle.Fill;
        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {
            tableLayoutPanel3.Dock = DockStyle.Fill;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var db = DatabaseController.Instance;
            var user = db.AuthenticateUser(textBox1.Text.Trim(), textBox2.Text.Trim());

            if (user != null)
            {
                MessageBox.Show($"Hoþ geldiniz, {user.FullName}!", "Giriþ Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                Form targetForm;
                switch (user.Role)
                {
                    case UserRole.Admin:
                        targetForm = new AdminPanel();
                        break;
                    case UserRole.Staff:
                        targetForm = new StaffPanel();
                        break;
                    case UserRole.Student:
                    default:
                        targetForm = new StudentPanel();
                        break;
                }

                targetForm.Show();
                this.Hide();
                targetForm.FormClosed += (s, args) => 
                {
                    db.Logout();
                    this.Show();
                    textBox1.Clear();
                    textBox2.Clear();
                };
            }
            else
            {
                MessageBox.Show("E-posta veya þifre hatalý!", "Giriþ Baþarýsýz", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            Register registerForm = new Register();
            registerForm.FormClosed += (s, args) => this.Show();
            registerForm.Show();
        }
    }
}
