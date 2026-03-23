using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EmployeeManagement.ENTITY;

namespace EmployeeManagement.DAL
{
    public class EmployeeRepository : IEmployeeRepository
    {
        public void Insert(Employee emp)
        {
            using (SqlConnection con = DBConnectionHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertEmployee", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Name", emp.Name);
                cmd.Parameters.AddWithValue("@Age", emp.Age);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Employee emp)
        {
            using (SqlConnection con = DBConnectionHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateEmployee", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", emp.Id);
                cmd.Parameters.AddWithValue("@Name", emp.Name);
                cmd.Parameters.AddWithValue("@Age", emp.Age);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection con = DBConnectionHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteEmployee", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Employee> GetAll()
        {
            List<Employee> list = new List<Employee>();

            using (SqlConnection con = DBConnectionHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllEmployee", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Employee
                    {
                        Id = (int)dr["Id"],
                        Name = dr["Name"].ToString(),
                        Age = (int)dr["Age"]
                    });
                }
            }

            return list;
        }

        public Employee GetById(int id)
        {
            Employee emp = null;

            using (SqlConnection con = DBConnectionHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetEmployeeById", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    emp = new Employee
                    {
                        Id = (int)dr["Id"],
                        Name = dr["Name"].ToString(),
                        Age = (int)dr["Age"]
                    };
                }
            }

            return emp;
        }
    }
}