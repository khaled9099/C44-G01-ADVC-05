using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_ADVC_05
{
    
    public class Club
    {
        public int ClubID { get; set; }
        public string ClubName { get; set; }

        List<Employee> Members = new List<Employee>();

        public void AddMember(Employee E)
        {
            Members.Add(E);
            E.EmployeeLayoff += RemoveMember;
        }

        public void RemoveMember(object sender, EmployeeLayoffEventArgs e)
        {
            Employee emp = sender as Employee;
            int age = DateTime.Now.Year - emp.BirthDate.Year;

            if (emp.VacationStock < 0)
            {
                Members.Remove(emp);
                Console.WriteLine($"Employee removed from Club because {e.Cause}");
            }
            else if (age > 60)
            {
                Console.WriteLine("Employee over 60 will remain in the club");
            }
        }
    }

}
