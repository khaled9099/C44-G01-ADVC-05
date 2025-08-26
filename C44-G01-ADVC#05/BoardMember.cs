using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_ADVC_05
{

    public class BoardMember : Employee
    {
        public void Resign()
        {
            Layoff("Board Member resigned");
        }

        public new int VacationStock
        {
            get { return 0; }
            set { }
        }

        public override void EndOfYearOperation()
        {
            // Board Members are not retired due to age
        }
    }

}
