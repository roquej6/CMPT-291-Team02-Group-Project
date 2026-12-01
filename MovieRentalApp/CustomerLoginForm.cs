using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MovieRentalApp
{
    public partial class CustomerLoginForm : Form
    {
        public CustomerLoginForm()
        {
            InitializeComponent();
        }


        //Handles Login
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            if (email == "")
            {
                MessageBox.Show("Please enter your email.");
                return;
            }

            try
            {
                DataTable dt = Db.Query(
                    "SELECT customer_id, name, email " +
                    "FROM customer " +
                    "WHERE email = @email AND account_active = 1",
                    Db.P("@email", SqlDbType.VarChar, 100, email));

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Email not found or account is inactive.");
                    return;
                }

                if (dt.Rows.Count > 1)
                {
                    MessageBox.Show("Multiple accounts found.");
                    return;
                }

                string customerId = dt.Rows[0]["customer_id"].ToString();

                new CustomerDashboardForm(customerId).ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message);
            }
        }
    }
}
