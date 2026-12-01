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
    public partial class CustomerDashboardForm : Form
    {
        private readonly string customerId;

        public CustomerDashboardForm(string id)
        {
            InitializeComponent();
            customerId = id;

            //Load the customer's name and display it in the label
            cboGenre.DisplayMember = "genre";
            cboGenre.ValueMember = "genre";
            cboGenre.DataSource = Db.Query(
                "SELECT 'All Genres' AS genre " +
                "UNION " +
                "SELECT genre FROM movie " +
                "ORDER BY genre");
            cboGenre.SelectedValue = "All Genres";


            LoadMovies();
        }


        //Filters movies based on the title, genre, and actor name entered by the customer. If no filters are applied, all movies will be displayed.
        private void btnFilter_Click(object sender, EventArgs e)
        {
            LoadMovies();
        }

        private void LoadMovies()
        {
            dgvSearchResult.DataSource = Db.Query(
                "SELECT DISTINCT m.movie_id AS ID, " +
                "m.title AS Title, m.genre AS Genre " +
                "FROM movie AS m " +
                "LEFT JOIN acted_in AS ai ON m.movie_id = ai.movie_id " +
                "LEFT JOIN actor AS a ON ai.actor_id = a.actor_id " +
                "WHERE m.title LIKE @Title " +
                "AND (@Genre = '' OR m.genre = @Genre) " +
                "AND (@Actor = '%%' OR a.name LIKE @Actor) " +
                "ORDER BY m.title",

                Db.P("@Title", SqlDbType.VarChar, 102,
                    "%" + txtTitle.Text.Trim() + "%"),

                Db.P("@Genre", SqlDbType.VarChar, 50,
                    cboGenre.Text == "All Genres"
                    ? "" : cboGenre.Text),

                Db.P("@Actor", SqlDbType.VarChar, 102,
                    "%" + txtActor.Text.Trim() + "%"));

            //enable/disable buttons that doesnt make sense to click based on the current state of the form
            btnRent.Enabled = true;
            btnExpire.Enabled = false;
        }

        //Check to see if Customer already has 5 active rentals. If so, they cannot rent another movie until one of their rentals expires.
        private bool check_active_rental()
        {
            DataTable dt = Db.Query(
                "SELECT COUNT(*) AS active_rentals " +
                "FROM rental " +
                "WHERE customer_id = @customerId AND expired = 0",
                Db.P("@customerId", SqlDbType.VarChar, 5, customerId));

            int activeRentals = Convert.ToInt32(dt.Rows[0]["active_rentals"]);
            if (activeRentals >= 5)
            {
                MessageBox.Show("You have reached the maximum number of active rentals (5). Please expire a movie before renting another.");
                return false;
            }
            else
            {
                return true;
            }
        }

        //Initiate the rental process for a selected movie. If the customer has already rented 5 movies, they cannot rent another one until one of their rentals expires.
        private void btnRent_Click(object sender, EventArgs e)
        {
            //Check to see if the customer has reached the maximum number of active rentals
            if (!check_active_rental())
            {
                return;
            }

            if (dgvSearchResult.CurrentRow == null)
            {
                MessageBox.Show("Please select a movie.");
                return;
            }

            string movieId = dgvSearchResult.CurrentRow.Cells["ID"].Value.ToString();

            //checks to see if the movie is available for rent. If not, it will display a message to the customer.
            DataTable dt = Db.Query(
                "SELECT available FROM movie WHERE movie_id = @id",
                Db.P("@id", SqlDbType.VarChar, 5, movieId));

            if (dt.Rows.Count == 0 ||
                !Convert.ToBoolean(dt.Rows[0]["available"]))
            {
                MessageBox.Show("This movie is currently unavailable.");
                return;
            }

            //Check to see if the customer has already rented this movie. 
            DataTable existingRental = Db.Query(
                "SELECT rental_id FROM rental " +
                "WHERE customer_id = @customerId " +
                "AND movie_id = @movieId AND expired = 0",

                Db.P("@customerId", SqlDbType.VarChar, 5, customerId),
                Db.P("@movieId", SqlDbType.VarChar, 5, movieId));

            if (existingRental.Rows.Count > 0)
            {
                MessageBox.Show("You have already rented this movie.");
                return;
            }

            //generate an identifier
            string rentalId = "R" + Guid.NewGuid().ToString("N").Substring(0, 4);

            string url = rentalId;

            try
            {
                Db.Execute(
                    "INSERT INTO rental " +
                    "(rental_id, date_added, expired, movie_id, URL, customer_id) " +
                    "VALUES (@id, GETDATE(), 0, @movie, @url, @customer)",

                    Db.P("@id", SqlDbType.VarChar, 5, rentalId),
                    Db.P("@movie", SqlDbType.VarChar, 5, movieId),
                    Db.P("@url", SqlDbType.VarChar, 50, url),
                    Db.P("@customer", SqlDbType.VarChar, 5, customerId));

                MessageBox.Show("Movie successfully rented!");

                LoadMovies();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rental failed: " + ex.Message);
            }
        }

        //Clicking the button will run the LoadRentals method
        private void btnViewRentals_Click(object sender, EventArgs e)
        {
            LoadRentals();
        }

        //Load the customer's rentals and display them in the DataGridView. The rentals are sorted by their expiration status and date added.
        private void LoadRentals()
        {
            dgvSearchResult.DataSource = Db.Query(
                "SELECT " +
                "r.rental_id AS [Rental ID], " +
                "m.title AS Title, " +
                "m.genre AS Genre, " +
                "r.URL AS URL, " +
                "CASE WHEN r.expired = 1 THEN 'EXPIRED' ELSE 'ACTIVE' END AS Activity " +
                "FROM rental AS r " +
                "JOIN movie AS m ON r.movie_id = m.movie_id " +
                "WHERE r.customer_id = @id " +
                "ORDER BY r.expired, r.date_added DESC",

                Db.P("@id", SqlDbType.VarChar, 5, customerId));

            btnRent.Enabled = false;
            btnExpire.Enabled = true;
        }

        //Expire a selected rental. The rental will be marked as expired in the database, and the customer will no longer have access to it.
        private void btnExpire_Click(object sender, EventArgs e)
        {
            if (dgvSearchResult.CurrentRow == null)
            {
                MessageBox.Show("Please select a rental.");
                return;
            }

            string rentalId = dgvSearchResult.CurrentRow.Cells["Rental ID"].Value.ToString();

            if (MessageBox.Show("Are you sure you want to expire this rental?",
                "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int rows = Db.Execute(
                    "UPDATE rental " +
                    "SET expired = 1 " +
                    "WHERE rental_id = @id AND customer_id = @customerId " +
                    "AND expired = 0",

                    Db.P("@id", SqlDbType.VarChar, 5, rentalId),
                    Db.P("@customerId", SqlDbType.VarChar, 5, customerId));

                if (rows > 0)
                {
                    MessageBox.Show("Rental successfully expired.");
                }
                else
                {
                    MessageBox.Show("No active rental found.");
                }

                LoadRentals();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Expiration failed: " + ex.Message);
            }
        }

        //Clicking the button will open the ViewBalanceForm, which displays the customer's current balance based on their active rentals.
        private void btnViewBalance_Click(object sender, EventArgs e)
        {
            new ViewBalanceForm(customerId).ShowDialog();
        }
    }
}
