using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Employee
{
    public class SalesEmployee : Employee
    {
        public int AcheviedTarget { get; set; }
        public bool CheckTarget(int Quota) 
        {
            if (AcheviedTarget >= Quota)
            {
                OnEmployeeLayOff(new EmployeeLayOffEventArgs
                {
                    Cause = LayOffCause.TargetNotAchieved
                });
                return false;
            }
            return true;
        }
        public override void EndOfYearOperation() 
        {
            int age = DateTime.Now.Year - Birthdate.Year;
            if (Birthdate > DateTime.Now.AddYears(-age)) age--;
            if (age > 60)
                OnEmployeeLayOff(new EmployeeLayOffEventArgs
                {
                    Cause = LayOffCause.AgeAbove60
                });
        }
    }
}
