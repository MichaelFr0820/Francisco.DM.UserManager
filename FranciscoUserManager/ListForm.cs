using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FranciscoProject;

namespace Labitoria.JD.UserManager
{
    public partial class ListForm : Form
    {
        UserRepository userRepository = new UserRepository();

        public ListForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            CreateForm form = new CreateForm();
            form.ShowDialog();
        }

        private void dgViewUsers_CellContentClick(object sender, EventArgs e)
        {
            MessageBox.Show("Welcome to User Manager");

            LoadUsersToTableView();
        }

        private void LoadUsersToTableView()
        {
            List<UserModel> users = userRepository.GetAll();
            dgViewUsers.DataSource = users;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsersToTableView();

        }
    }
}
