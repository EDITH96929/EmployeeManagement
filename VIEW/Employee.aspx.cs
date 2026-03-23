using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeManagement.VIEW
{
    public partial class Employee : System.Web.UI.MasterPage
    {
        public int Id { get; internal set; }
        public int Age { get; internal set; }
        public string Name { get; internal set; }

        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}