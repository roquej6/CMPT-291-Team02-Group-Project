using Microsoft.Data.SqlClient;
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
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }
        private void LoadReportMRI()
        {
            dgvReports.DataSource = Db.Query(
                "SELECT Year(date_added) AS year, Month(date_added) AS month, count(rental_id) AS num_of_rentals, count(rental_id) * 5 AS total_charges FROM rental GROUP BY Year(date_added), Month(date_added) ORDER BY year, month");
        }
        private void LoadReportMAC()
        {
            dgvReports.DataSource = Db.Query(
                "select c.customer_id, c.name AS customerName, count(*) AS total_rentals, count(*) * 5 AS total_charges From customer AS c join rental as r ON c.customer_id = r.customer_id join rental As rt on r.rental_id = rt.rental_id Group by c.customer_id, c.name Order by total_rentals DESC");
        }
        private void LoadReportMFRM()
        {
            dgvReports.DataSource = Db.Query(
                "Select TOP 5 WITH TIES m.title, m.genre, count(distinct r.rental_id) AS num_of_rentals, AVG(mr.rating) AS avg_rating From movie AS m join rental AS R ON m.movie_id = r.movie_id left join movie_ratings AS mr ON m.movie_id = mr.movie_id Group By m.movie_id, m.title, m.genre Order by num_of_rentals DESC");
        }
        private void LoadReportMRBF()
        {
            try
            {
                string value = textBox4.Text.Trim();
                string type = cboType.Text.Trim();

                dgvReports.DataSource = Db.Query(
                "Select r.date_added AS rental_date, c.name AS customer_name, m.title AS title, m.genre AS genre, e.name As processing_employee, r.expired as status From rental AS r join customer AS c ON r.customer_id = c.customer_id join movie as m ON r.movie_id = m.movie_id join manage as mg on c.customer_id = mg.customer_id join employee as e on mg.employee_id = e.employee_id Where ((@FilterType = 'Title' AND m.title like @FilterValue) OR (@FilterType = 'Genre' AND m.genre like @FilterValue) OR (@FilterType = 'Customer' AND c.name like @FilterValue)) ORDER BY r.date_added DESC;",
                Db.P("@FilterValue", SqlDbType.VarChar, 50,
                "%" + value + "%"),
                Db.P("@FilterType", SqlDbType.VarChar, 15,
                type));
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"{ex.Message}");
            }
        }
        private void LoadReportMWMR()
        {
            try
            {
                string rating = txtSearch.Text.Trim();
                if (!(rating.All(Char.IsDigit)) || rating == "") { rating = "0"; }
                dgvReports.DataSource = Db.Query(
                    "Select m.title, count(mr.rating) AS num_of_ratings, AVG(cast(mr.rating AS float)) AS avg_rating From movie AS m join movie_ratings AS mr oN m.movie_id = mr.movie_id Where m.movie_id IN ( Select movie_id From movie_ratings Where rating >= @RatingValue ) Group By m.movie_id, m.title Order BY avg_rating DESC;",
                    Db.P("@RatingValue", SqlDbType.Int, 50,
                    rating));
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"{ex.Message}");
            }
        }
        private void dgvReports_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnReportMRI_Click(object sender, EventArgs e)
        {
            LoadReportMRI();
        }

        private void btnReportMFRM_Click(object sender, EventArgs e)
        {
            LoadReportMFRM();
        }

        private void btnReportMAC_Click(object sender, EventArgs e)
        {
            LoadReportMAC();
        }

        private void btnReportMRBF_Click(object sender, EventArgs e)
        {
            LoadReportMRBF();
        }

        private void btnReportMWMR_Click(object sender, EventArgs e)
        {
            LoadReportMWMR();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
