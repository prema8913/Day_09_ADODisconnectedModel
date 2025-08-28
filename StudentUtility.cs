using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ADODisconnectedDemo
{
    internal class StudentUtility
    {
        private string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Trusted_Connection=True;";
        private SqlDataAdapter adapter;
        private DataSet ds;
        private SqlConnection con;

        public StudentUtility()
        {
            con = new SqlConnection(connectionString);
            adapter = new SqlDataAdapter("SELECT * FROM Student", con);

            // Auto-generate INSERT, UPDATE, DELETE
            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

            ds = new DataSet();
            adapter.Fill(ds, "Student");
        }

        // Get All Students
        public DataTable GetAllStudents()
        {
            return ds.Tables["Student"];
        }

        // Add Student
        public void AddStudent(Student stu)
        {
            DataRow row = ds.Tables["Student"].NewRow();
            row["StuID"] = stu.StuID;
            row["StutName"] = stu.StutName;
            row["Marks"] = stu.Marks;
            ds.Tables["Student"].Rows.Add(row);
        }

        // Update Student
        public void UpdateStudent(Student stu)
        {
            DataRow[] rows = ds.Tables["Student"].Select($"StuID={stu.StuID}");
            if (rows.Length > 0)
            {
                rows[0]["StutName"] = stu.StutName;
                rows[0]["Marks"] = stu.Marks;
            }
        }

        // Delete Student
        public void DeleteStudent(int id)
        {
            DataRow[] rows = ds.Tables["Student"].Select($"StuID={id}");
            if (rows.Length > 0)
            {
                rows[0].Delete();
            }
        }

        // Save Changes back to DB
        public void SaveChanges()
        {
            adapter.Update(ds, "Student");
        }
    }
}
