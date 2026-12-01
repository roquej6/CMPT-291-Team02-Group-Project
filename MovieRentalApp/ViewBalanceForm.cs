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
    public partial class ViewBalanceForm : Form
    {
        private string customerId;

        public ViewBalanceForm(string Id)
        {
            InitializeComponent();
            customerId = Id;
            LoadRentals();
        }

        private void ViewBalanceForm_Load(object sender, EventArgs e)
        {

        }

        //Loads rentals and calculates the balance for the customer. The balance is calculated as $5 per rental.
        private void LoadRentals()
        {
            dgvViewRentals.DataSource = Db.Query(
                "SELECT m.title AS Title," +
                "r.date_added AS [Date Rented], " +
                "CASE WHEN r.expired = 1 THEN 'Yes' " +
                "ELSE 'No' END AS Expired " +
                "FROM rental AS r " +
                "JOIN movie AS m ON r.movie_id = m.movie_id " +
                "WHERE r.customer_id = @id " +
                "ORDER BY r.date_added DESC",

                Db.P("@id", SqlDbType.VarChar, 5, customerId));

            int totalRentals = dgvViewRentals.Rows.Count;
            decimal balance = totalRentals * 5.00m;

            labelBalance.Text = $"Balance: ${balance:F2}";
        }

        private void labelTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
