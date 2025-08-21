using ConsoleApp1.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Department
{
    public class Department
    {
        public int DeptID { get; set; }
        public string DeptName { get; set; }
        List<Employee.Employee> Staff = new List<Employee.Employee>();
        public void addstaff (Employee.Employee e)
        {
            Staff.Add(e);
            e.EmployeeLayOff += removeStaff;
        }
        public void removeStaff(object sender , EmployeeLayOffEventArgs e)
        {
          if (sender is Employee.Employee emp  && Staff.Contains(emp)) 
            {
                Staff.Remove(emp);
                Console.WriteLine($"Employee with ID {emp.employeeId} has been removed from the department due to: {e.Cause}"); 
            }
        }

    }
}
