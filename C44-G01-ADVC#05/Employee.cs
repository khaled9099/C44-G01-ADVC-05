using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_ADVC_05
{
  

    public class Employee
    {
        public event EventHandler<EmployeeLayoffEventArgs> EmployeeLayoff;

        public int EmpID { get; set; }
        public DateTime BirthDate { get; set; }
        public int VacationStock { get; set; }

        public bool RequestVacation(DateTime from, DateTime to)
        {
            int days = (to - from).Days + 1;
            if (VacationStock - days < 0)
            {
                OnEmployeeLayoff(new EmployeeLayoffEventArgs("Vacation Stock < 0"));
                return false;
            }
            VacationStock -= days;
            return true;
        }

        public virtual void EndOfYearOperation()
        {
            int age = DateTime.Now.Year - BirthDate.Year;
            if (age > 60)
            {
                OnEmployeeLayoff(new EmployeeLayoffEventArgs("Age > 60"));
            }
        }

        protected virtual void OnEmployeeLayoff(EmployeeLayoffEventArgs e)
        {
            EmployeeLayoff?.Invoke(this, e);
        }

        public void Layoff(string cause)
        {
            OnEmployeeLayoff(new EmployeeLayoffEventArgs(cause));
        }
    }

}
