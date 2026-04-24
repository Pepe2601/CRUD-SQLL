using System.Data;
using System.Data.SqlClient;

namespace Projekt_CRUDSQL
{
    public partial class Form1 : Form
    {

        SqlConnection con = new SqlConnection("Data Source=localhost;Initial Catalog=projektBazy;Integrated Security=True");
        SqlCommand cmd;
        SqlDataAdapter adapt;
        int StudentID = 0;

        private void DisplayData()
        {
            con.Open();
            DataTable dt = new DataTable();
            adapt = new SqlDataAdapter("select * from Students", con);
            adapt.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
        }

        private void clearFields()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
        }
        public Form1()
        {
            InitializeComponent();
            DisplayData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "" && textBox2.Text != "" && textBox3.Text != "")
            {
                cmd = new SqlCommand("sp_InsertStudent", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StudentName", textBox1.Text);
                cmd.Parameters.AddWithValue("@StudentAddress", textBox2.Text);
                cmd.Parameters.AddWithValue("@StudentIndex", textBox3.Text);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Dodano Studenta!");
                DisplayData();
                clearFields();
            }
            else
            {
                MessageBox.Show("Proszê wprowadŸ wszystkie wymagane dane!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (StudentID != 0)
            {
                cmd = new SqlCommand("sp_DeleteStudent", con);
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StudentID", StudentID);
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Dane studenta usuniêto pomyœlnie!");
                DisplayData();
                clearFields();
            }
            else
            {
                MessageBox.Show("Proszê wybierz rekord przeznaczony do usuniêcia");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "" && textBox2.Text != "" && textBox3.Text != "")
            {
                cmd = new SqlCommand("sp_UpdateStudent", con);
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StudentID", StudentID);
                cmd.Parameters.AddWithValue("@StudentName", textBox1.Text);
                cmd.Parameters.AddWithValue("@StudentAddress", textBox2.Text);
                cmd.Parameters.AddWithValue("@StudentIndex", textBox3.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Dane studenta edytowano pomyœlnie");
                con.Close();
                DisplayData();
            }
            else
            {
                MessageBox.Show("Proszê wybierz rekord do aktualizacji");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            StudentID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());

            textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
        }
    }
}