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
    public partial class RentalForm : Form
    {
        public RentalForm()
        {
            InitializeComponent();
            LoadCustomers();
        }

        //Search for customers based on name and/or ID
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            dgvResults.DataSource = Db.Query(
                "SELECT c.customer_id AS ID, " +
                "c.name AS Name, " +
                "COUNT(r.rental_id) * 5.00 AS Balance, " +
                "CASE WHEN c.account_active = 1 THEN 'Yes' " +
                "ELSE 'No' END AS Active " +
                "FROM customer AS c " +
                "LEFT JOIN rental AS r ON c.customer_id = r.customer_id " +
                "WHERE c.name LIKE @Name " +
                "AND c.customer_id LIKE @Id " +
                "GROUP BY c.customer_id, c.name, c.account_active " +
                "ORDER BY c.name",

                Db.P("@Name", SqlDbType.VarChar, 52,
                    "%" + txtName.Text.Trim() + "%"),

                Db.P("@Id", SqlDbType.VarChar, 7,
                    "%" + txtId.Text.Trim() + "%"));
        }

        //Disable account button click event handler
        private void btnDisable_Click(object sender, EventArgs e)
        {
            if (dgvResults.CurrentRow == null)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }

            string id = dgvResults.CurrentRow
                .Cells["ID"].Value.ToString();

            if (dgvResults.CurrentRow.Cells["Active"]
                .Value.ToString() == "No")
            {
                MessageBox.Show("This account is already disabled.");
                return;
            }

            if (MessageBox.Show("Are you sure you want to disable this account?",
                "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int rows = Db.Execute(
                    "UPDATE customer " +
                    "SET account_active = 0 " +
                    "WHERE customer_id = @id AND account_active = 1",

                    Db.P("@id", SqlDbType.VarChar, 5, id));

                if (rows > 0)
                {
                    MessageBox.Show("Customer account disabled.");
                }
                else
                {
                    MessageBox.Show("No active account found.");
                }

                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

    }
}
