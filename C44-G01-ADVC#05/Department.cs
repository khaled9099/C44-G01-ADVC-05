using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_ADVC_05
{
   

    public class Department
    {
        public int DeptID { get; set; }
        public string DeptName { get; set; }

        List<Employee> Staff = new List<Employee>();

        public void AddStaff(Employee E)
        {
            Staff.Add(E);
            E.EmployeeLayoff += RemoveStaff;
        }

        public void RemoveStaff(object sender, EmployeeLayoffEventArgs e)
        {
            Staff.Remove(sender as Employee);
            Console.WriteLine($"Employee removed from Department because {e.Cause}");
        }
    }

}
