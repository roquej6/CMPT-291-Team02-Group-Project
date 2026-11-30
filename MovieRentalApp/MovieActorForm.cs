using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MovieRentalApp
{
    public partial class MovieActorForm : Form
    {
        public MovieActorForm()
        {
            InitializeComponent();
            dgvActors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActors.MultiSelect = false;
            dgvActors.ReadOnly = true;
        }

        private void LoadActors()
        {
            if (cmbMovies.SelectedValue == null)
                return;

            dgvActors.DataSource = Db.Query(
                "SELECT a.actor_id, a.name " +
                "FROM actor AS a " +
                "INNER JOIN acted_in AS ai " +
                "    ON a.actor_id = ai.actor_id " +
                "WHERE ai.movie_id = @movie_id " +
                "ORDER BY a.name; ",

            Db.P("@movie_id", SqlDbType.VarChar, 5, cmbMovies.SelectedValue)
            );

            dgvActors.Columns["actor_id"].Visible = false;

            dgvActors.Columns["name"].HeaderText = "Actor Name";
        }

        private void btnLinkActor_Click(object sender, EventArgs e)
        {
            if (cmbMovies.SelectedValue == null || cmbActors.SelectedValue == null)
            {
                MessageBox.Show("Please select both a movie and an actor.");
                return;
            }
            try
            {
                Db.Execute(
                    "INSERT INTO acted_in (actor_id, movie_id) VALUES (@actor_id, @movie_id)",
                    Db.P("@actor_id", SqlDbType.VarChar, 5, cmbActors.SelectedValue),
                    Db.P("@movie_id", SqlDbType.VarChar, 5, cmbMovies.SelectedValue)
                );
                LoadActors();
                MessageBox.Show("Actor successfully linked to movie!");
            }
            catch (SqlException ex)
            {
                //SQL error codes for violation of primary key or constraint (2627) or duplicate ket in unique index (2601)
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("This actor is already linked to this movie.");
                }
                else
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            }
        }
        private void btnRemoveActor_Click(object sender, EventArgs e)
        {
            //check if there are actors to remove
            if (dgvActors.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Error: There are no actors linked to this movie to remove.",
                    "No Actors to Remove",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }



            if (dgvActors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an actor to remove.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this actor from the movie?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            string actorId = dgvActors.SelectedRows[0].Cells["actor_id"].Value?.ToString() ?? "";
            string movieId = cmbMovies.SelectedValue?.ToString() ?? "";

            try
            {
                Db.Execute(
                    "DELETE FROM acted_in WHERE actor_id = @actor_id AND movie_id = @movie_id",
                Db.P("@actor_id", SqlDbType.VarChar, 5, actorId),
                Db.P("@movie_id", SqlDbType.VarChar, 5, movieId)
);

                LoadActors();

                MessageBox.Show("Actor successfully removed from movie!");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
        private void cmbMovies_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadActors();
        }


        private void MovieActorForm_Load(object sender, EventArgs e)
        {
            cmbMovies.DisplayMember = "title";
            cmbMovies.ValueMember = "movie_id";
            cmbMovies.DataSource = Db.Query("SELECT movie_id, title FROM movie ORDER BY title");

            cmbActors.DisplayMember = "name";
            cmbActors.ValueMember = "actor_id";
            cmbActors.DataSource = Db.Query("SELECT actor_id, name FROM actor ORDER BY name");
        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
