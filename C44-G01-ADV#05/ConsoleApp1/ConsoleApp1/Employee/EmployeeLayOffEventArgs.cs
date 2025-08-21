using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Employee
{
    public enum LayOffCause
    {
        VacationStockNegative,
        AgeAbove60,
        TargetNotAchieved,
        Resigned
    }
    public class EmployeeLayOffEventArgs : EventArgs
    {
        public LayOffCause Cause { get; set; }
    }
}
