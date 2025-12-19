using Görsel_Programlama_Odev.Models;

namespace Görsel_Programlama_Odev.Forms
{
    public partial class AddUserForm : Form
    {
        private readonly DatabaseController db;

        public AddUserForm()
        {
            InitializeComponent();
            db = DatabaseController.Instance;
            LoadRoles();
        }

        private void LoadRoles()
        {
            cmbRole.Items.Clear();
            cmbRole.Items.Add("Personel");
            cmbRole.Items.Add("Yönetici");
            cmbRole.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validasyon
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Ad boþ býrakýlamaz!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSurname.Text))
            {
                MessageBox.Show("Soyad boþ býrakýlamaz!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSurname.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Geçerli bir e-posta adresi giriniz!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text) || txtPassword.Text.Length < 4)
            {
                MessageBox.Show("Þifre en az 4 karakter olmalýdýr!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            // Rol belirleme (0: Personel, 1: Yönetici -> +1 yaparak Staff=1, Admin=2)
            UserRole role = cmbRole.SelectedIndex == 0 ? UserRole.Staff : UserRole.Admin;

            if (db.AddStaff(txtName.Text.Trim(), txtSurname.Text.Trim(), txtEmail.Text.Trim(),
                txtPhone.Text.Trim(), txtPassword.Text.Trim(), role))
            {
                MessageBox.Show("Kullanýcý baþarýyla eklendi!", "Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Kullanýcý eklenemedi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
