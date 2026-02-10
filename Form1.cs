using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace DatabaseApplication
{
    public partial class Form1 : Form
    { 
        int studentId = 0;
        String connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\DC\\OneDrive\\Desktop\\DatabaseApplication\\University.mdf;Integrated Security=True";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] city = { "Anand", "Rajkot", "Ahmedabad", "Baroda" };
            string[] course = { "BCA", "BBA", "B.sc(IT)", "B.Com" };
            
            cmbCity.DataSource = city;
            cmbCity.Refresh();

            cmbCourse.DataSource = course;
            cmbCourse.Refresh();

            //SqlConnection conn = new SqlConnection(connectionString);
            //SqlConnection conn = new SqlConnection();
            //conn.ConnectionString = connectionString;
            //conn.Open();
            //if(conn.State == ConnectionState.Open)
            //{
            //    MessageBox.Show("Connection is opened");
            //}
            //else
            //{
            //    MessageBox.Show("Connection is not opened");
            //}
            //conn.Close();
            //conn.Dispose();
            LoadData();
        }

        private void btnConnection_Click(object sender, EventArgs e)
        {
        
            //SqlConnection conn = new SqlConnection();
            //conn.ConnectionString = connectionString;

            ////SqlCommand command = new SqlCommand("Select * from Student", conn);
            //SqlCommand command = new SqlCommand();
            //command.CommandText = "Select * from Student";
            //command.Connection = conn;

            //SqlDataAdapter adapter = new SqlDataAdapter(command);
            //DataSet dataSet = new DataSet();

            //adapter.Fill(dataSet);
            //dgvStudent.DataSource = dataSet.Tables[0];
            //dgvStudent.Refresh();


        }
        private void ClearData()
        {
            txtAddress.Clear();
            txtName.Clear();
            rdbMale.Checked = true;
            nudMobileNo.Value = 7000000000;

        }
        private void btnShow_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand();
            command.Connection = conn;
            String name = txtName.Text;
            decimal mobileNo = nudMobileNo.Value;
            String gender = rdbMale.Checked ? "Male" : "Female";
            String address = txtAddress.Text;
            String city = cmbCity.Text;
            string course = cmbCourse.Text;
            if (studentId != 0)
            {
                command.CommandText = "Update Student set Name = @Name, " +
                    "Gender=@Gender," +
                    "Address = @Address,City = @City,Course = @Course," +
                    "MobileNo=@MobileNo where StudentId = @StudentId";
                command.Parameters.Add("@Name", SqlDbType.VarChar, 30).Value = name;
                command.Parameters.Add("@Gender", SqlDbType.VarChar, 6).Value = gender;
                command.Parameters.Add("@Address", SqlDbType.VarChar, 100).Value = address;
                command.Parameters.Add("@City", SqlDbType.VarChar, 30).Value = city;
                command.Parameters.Add("@Course", SqlDbType.VarChar, 30).Value = course;
                command.Parameters.Add("@MobileNo", SqlDbType.Decimal).Value = mobileNo;
                command.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
                conn.Open();
                command.ExecuteNonQuery();
                command.Dispose();
                conn.Close();
                conn.Dispose();
                studentId = 0;
                MessageBox.Show("A record is updated successfully");
                ClearData();
                LoadData();
            }
            else
            {

                command.CommandText = "Insert into Student(Name,Gender,Address," +
                    "City,Course,MobileNo)" +
                    " values(@Name,@Gender,@Address,@City,@Course,@MobileNo)";
                command.Parameters.Add("@Name", SqlDbType.VarChar, 30).Value = name;
                command.Parameters.Add("@Gender", SqlDbType.VarChar, 6).Value = gender;
                command.Parameters.Add("@Address", SqlDbType.VarChar, 100).Value = address;
                command.Parameters.Add("@City", SqlDbType.VarChar, 30).Value = city;
                command.Parameters.Add("@Course", SqlDbType.VarChar, 30).Value = course;
                command.Parameters.Add("@MobileNo", SqlDbType.Decimal).Value = mobileNo;
                conn.Open();
                command.ExecuteNonQuery();
                command.Dispose();
                conn.Close();
                conn.Dispose();
                MessageBox.Show("A record is inserted successfully");
                ClearData() ;
                LoadData();
            }
            
        }
        private void LoadData()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand("Select * from Student");
            command.Connection = conn;

            SqlDataAdapter adapter = new SqlDataAdapter(command);
            //adapter.SelectCommand = command;
            DataSet ds = new DataSet();
            adapter.Fill(ds);

            dgvStudent.DataSource = ds.Tables[0];
            dgvStudent.Refresh();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure want to delete?", 
                "Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                
                
                SqlConnection conn = new SqlConnection(connectionString);
                SqlCommand command = new SqlCommand();
                command.Connection = conn;
                int studentId = 
                    Convert.ToInt32(dgvStudent.SelectedRows[0].Cells[0].Value);
                command.CommandText = "Delete from Student where StudentId=@StudentId";
                command.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
                conn.Open();
                command.ExecuteNonQuery();
                command.Dispose();
                conn.Close();
                conn.Dispose();
                LoadData();
            }
            dgvStudent.ClearSelection();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            
            if(dgvStudent.SelectedRows.Count != 0)
            {
                DataGridViewRow selectedRow = dgvStudent.SelectedRows[0];
                studentId = Convert.ToInt32(selectedRow.Cells[0].Value);
                txtName.Text = selectedRow.Cells[1].Value.ToString();
                String gender = selectedRow.Cells[2].Value.ToString();
                if(gender == "Female") rdbFemale.Checked=true;
                else rdbMale.Checked=true;
                txtAddress.Text = selectedRow.Cells[3].Value.ToString();
                cmbCity.Text = selectedRow.Cells[4].Value.ToString();
                cmbCourse.Text = selectedRow.Cells[5].Value.ToString() ;
                nudMobileNo.Value = Convert.ToDecimal(selectedRow.Cells[6].Value);

            }
            else
            {
                MessageBox.Show("Select any row for update");
            }
        }

        

        private void btnCancel_Click(object sender, EventArgs e)
        {
            studentId = 0;
            dgvStudent.ClearSelection();
            ClearData();
        }

        private void gbStudent_Enter(object sender, EventArgs e)
        {

        }

        private void dgvStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
