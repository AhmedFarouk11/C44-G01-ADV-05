using ConsoleApp1.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Club
{
    public class Club
    {
        public int ClubID { get; set;  }
        public string ClubName { get; set; }
        private List<Employee.Employee> member = new List <Employee.Employee>();

        public void Addmemeber(Employee.Employee  e ) 
        {
            member.Add(e);
            e.EmployeeLayOff += RemoveMember;
        }
        public void RemoveMember(Object sender, EmployeeLayOffEventArgs e)
        {
            if (sender is Employee.Employee emp && member.Contains(emp))
            {
                if (e.Cause == LayOffCause.VacationStockNegative)
                {
                    member.Remove(emp);
                    Console.WriteLine($"Employee {emp.employeeId} removed from Club {ClubName} due to {e.Cause}");
                }
                else if (e.Cause == LayOffCause.AgeAbove60)
                {

                    Console.WriteLine($"Employee {emp.employeeId} is above 60 but remains a member of Club {ClubName}");
                }
            }
        }

    }
}
