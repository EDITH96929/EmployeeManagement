using System;
using EmployeeManagement.BAL;
using EmployeeManagement.ENTITY;

namespace EmployeeManagement.VIEW
{
    public partial class EmployeeReg : System.Web.UI.Page
    {
        EmployeeService service = new EmployeeService();

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee
            {
                Name = txtName.Text,
                Age = Convert.ToInt32(txtAge.Text)
            };

            service.AddEmployee(emp);
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee
            {
                Id = Convert.ToInt32(txtId.Text),
                Name = txtName.Text,
                Age = Convert.ToInt32(txtAge.Text)
            };

            service.UpdateEmployee(emp);
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            service.DeleteEmployee(Convert.ToInt32(txtId.Text));
        }

        protected void btnGetAll_Click(object sender, EventArgs e)
        {
            GridView1.DataSource = service.GetAllEmployees();
            GridView1.DataBind();
        }

        protected void btnGetById_Click(object sender, EventArgs e)
        {
            var emp = service.GetEmployeeById(Convert.ToInt32(txtId.Text));
            GridView1.DataSource = new[] { emp };
            GridView1.DataBind();
        }
    }
}