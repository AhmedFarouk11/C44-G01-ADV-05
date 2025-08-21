using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Employee
{
    public class Employee
    {
        public event EventHandler<EmployeeLayOffEventArgs> EmployeeLayOff;
        protected virtual void OnEmployeeLayOff(EmployeeLayOffEventArgs e)
        {
            EmployeeLayOff?.Invoke(this, e);
        }
        public int employeeId { get; set; }
        private DateTime birthdate;
        public DateTime Birthdate 
        {
            get { return birthdate; }
            set 
            {
               birthdate = value;
            }
        }
        private int vacationstock;
        public int Vacationstock
        {
            get { return vacationstock; }
            set { vacationstock = value; }
        }
        public bool RequestVacation (DateTime Datef , DateTime Dateto)
        {
            int RequestedDays = (Dateto - Datef).Days + 1;
            vacationstock -= RequestedDays;
            if (vacationstock < 0)
            {
                OnEmployeeLayOff(new EmployeeLayOffEventArgs { Cause = LayOffCause.VacationStockNegative });
                return false;
            }
            return true;
        }
        public virtual void EndOfYearOperation()
        {
            int age = DateTime.Now.Year - Birthdate.Year;
            if (Birthdate > DateTime.Now.AddYears(-age)) age--; 

            if (age > 60)
            {
                
                OnEmployeeLayOff(new EmployeeLayOffEventArgs { Cause = LayOffCause.AgeAbove60 });
            }
        }
    }
}
