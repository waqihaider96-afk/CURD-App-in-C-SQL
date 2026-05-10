using Microsoft.Data.SqlClient;
using System.Data;

namespace CurdEmployee_3._0
{
    public partial class Form1 : Form
    {

        private int selectedId = -1;
        public Form1()
        {
            InitializeComponent();
        }

        public void GetAllStudents()
        {
            try
            {
                using (SqlConnection conn = Database.Db.GetConnection())

                {
                    conn.Open();

                    string sqlQuery = "SELECT * FROM StudentDataTable;";

                    SqlDataAdapter adapter = new SqlDataAdapter(sqlQuery, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    StudentGrid.DataSource = dt;
                    StudentGrid.Columns["ID"].Visible = false;
                }
            }
            catch (SqlException ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtAge.Text) ||
                string.IsNullOrEmpty(TxtFullName.Text)
               || string.IsNullOrEmpty(TxtGender.Text)
               || string.IsNullOrEmpty(TxtCourse.Text)
               )
               

            {
                MessageBox.Show("All the inputs are required!");
                return;

            }

            if (!int.TryParse(TxtAge.Text, out int age))
            {
                MessageBox.Show("Please enter a valid numeric age.");
                return;
            }

            if (age < 18 || age > 40)
            {
                MessageBox.Show("Age must be between 18 and 40.");
                return;
            }

            try
            {
                using (SqlConnection conn = Database.Db.GetConnection())
                {
                    conn.Open();

                    string addSqlQurry = "INSERT INTO StudentDataTable(FULL_NAME,AGE,GENDER,COURSE) VALUES(@FN,@AGE,@GENDER,@COURSE); ";
                    SqlCommand cmd = new SqlCommand(addSqlQurry, conn);
                    cmd.Parameters.AddWithValue("@FN", TxtFullName.Text);
                    cmd.Parameters.AddWithValue("@AGE", age);
                    cmd.Parameters.AddWithValue("@GENDER", TxtGender.Text);
                    cmd.Parameters.AddWithValue("@COURSE", TxtCourse.Text);


                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)

                    {
                        MessageBox.Show("Student Added Successfully");
                        GetAllStudents();
                        ClearFields();
                    }
                }


            }

            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            GetAllStudents();
        }



        private void StudentGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)

            {
                DataGridViewRow row = StudentGrid.Rows[e.RowIndex];

                TxtAge.Text = row.Cells["AGE"].Value.ToString();
                TxtFullName.Text = row.Cells["FULL_NAME"].Value.ToString();
                TxtGender.Text = row.Cells["GENDER"].Value.ToString();
                TxtCourse.Text = row.Cells["COURSE"].Value.ToString();

                selectedId = Convert.ToInt32(row.Cells["ID"].Value);

            }
        }

        public void ClearFields()
        {
            TxtAge.Clear();
            TxtFullName.Clear();
            TxtCourse.Text = string.Empty;
            TxtGender.Text = string.Empty;

            selectedId = -1;

        }
        private void BtnUpdate_Click(object sender, EventArgs e)
        {

       if (string.IsNullOrEmpty(TxtAge.Text) ||
       string.IsNullOrEmpty(TxtFullName.Text) ||
       string.IsNullOrEmpty(TxtGender.Text) ||
       string.IsNullOrEmpty(TxtCourse.Text))
            {
                MessageBox.Show("All the inputs are required!");
                return;
            }

          
            if (!int.TryParse(TxtAge.Text, out int age))
            {
                MessageBox.Show("Please enter a valid numeric age.");
                return;
            }


            if (age < 18 || age > 40)
            {
                MessageBox.Show("Age must be between 18 and 40.");
                return;
            }
            try
            {
                using (SqlConnection conn = Database.Db.GetConnection())
                {
                    conn.Open();

                    string addSqlQurry = "UPDATE StudentDataTable SET FULL_NAME=@FN,AGE=@AGE,GENDER=@GENDER,COURSE=@COURSE WHERE ID=@id";
                    SqlCommand cmd = new SqlCommand(addSqlQurry, conn);
                    cmd.Parameters.AddWithValue("@FN", TxtFullName.Text);
                    cmd.Parameters.AddWithValue("@AGE", age);
                    cmd.Parameters.AddWithValue("@GENDER", TxtGender.Text);
                    cmd.Parameters.AddWithValue("@COURSE", TxtCourse.Text);
                    cmd.Parameters.AddWithValue("@id", selectedId);


                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)

                    {
                        MessageBox.Show("Student Updated Successfully");
                        GetAllStudents();
                        ClearFields();
                    }
                }
            }
            catch (SqlException ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = Database.Db.GetConnection())
                {
                    conn.Open();

                    string sqlQuery = "DELETE FROM StudentDataTable WHERE ID = @id";
                    SqlCommand cmd = new SqlCommand(sqlQuery, conn);
                    cmd.Parameters.AddWithValue("@id", selectedId);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)

                    {
                        MessageBox.Show("Student deleted successfully");
                        GetAllStudents();
                        ClearFields();
                    }
                }
            }
            catch (SqlException ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
    }
}
