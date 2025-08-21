using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Employee
{
    public class BoardMember: Employee
    {
        public string BoardPostion { get; set; }
        public void Resign()
        {
            Console.WriteLine($"Board Member {employeeId} resigned from position {BoardPostion}");
            OnEmployeeLayOff(new EmployeeLayOffEventArgs
            {
                Cause = LayOffCause.Resigned
            });
        }
    }
}
