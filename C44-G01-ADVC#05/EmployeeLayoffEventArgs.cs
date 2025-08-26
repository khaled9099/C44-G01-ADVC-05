using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_ADVC_05
{
   
    public class EmployeeLayoffEventArgs : EventArgs
    {
        public string Cause { get; set; }

        public EmployeeLayoffEventArgs(string cause)
        {
            Cause = cause;
        }
    }

}
