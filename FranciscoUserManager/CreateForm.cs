using FranciscoProject;

namespace Labitoria.JD.UserManager
{
    public partial class CreateForm : Form
    {
        public CreateForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text;
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            bool inputsAreValid = string.IsNullOrWhiteSpace(email)
                                   || string.IsNullOrWhiteSpace(username)
                                     || string.IsNullOrWhiteSpace(password);

            if (inputsAreValid)
            {
                MessageBox.Show("Please fill in all fields.",
                    "Validation Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else
            {
                UserRepository repository = new UserRepository();
                bool isUserAdded = repository.Add(email, username, password);
                if (isUserAdded)
                {
                    MessageBox.Show("User Created Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to create user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }
    }
}
