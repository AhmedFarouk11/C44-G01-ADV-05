using ConsoleApp1.Employee;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Employee
            //    Employee.Employee emp = new Employee.Employee
            //    {
            //        employeeId = 1,
            //        Birthdate = new DateTime(1960, 5, 15),
            //        Vacationstock = 10

            //    };
            //    emp.EmployeeLayOff += (sender, e) =>
            //    {
            //        Console.WriteLine($"Employee is laid off due to: {e.Cause}");
            //    };
            //    emp.RequestVacation(new DateTime(2023, 10, 1), new DateTime(2023, 10, 10));
            //    emp.EndOfYearOperation();
            //}
            #endregion
            #region Department
            //var department = new Department.Department
            //{
            //    DeptID = 1,
            //    DeptName = "HR"
            //};
            //var emp1 = new Employee.Employee
            //{
            //    employeeId = 1,
            //    Birthdate = new DateTime(1960, 5, 15),
            //    Vacationstock = 10
            //};
            //var emp2 = new Employee.Employee
            //{
            //    employeeId = 2,
            //    Birthdate = new DateTime(1985, 3, 20),
            //    Vacationstock = 5
            //};
            //department.addstaff(emp1);
            //department.addstaff(emp2);
            //emp1.RequestVacation(DateTime.Now, DateTime.Now.AddDays(10));
            //emp2.EndOfYearOperation();
            #endregion
            #region Club
            //    var club = new Club.Club
            //    {
            //        ClubID = 1,
            //        ClubName = "Sports Club"
            //    };
            //    var emp1 = new Employee.Employee
            //    {
            //        employeeId = 1,
            //        Birthdate = new DateTime(1960, 5, 15),
            //        Vacationstock = 10
            //    };
            //    var emp2 = new Employee.Employee
            //    {
            //        employeeId = 2,
            //        Birthdate = new DateTime(1985, 3, 20),
            //        Vacationstock = 5
            //    };
            //    club.Addmemeber(emp1);
            //club.Addmemeber(emp2);
            //emp1.RequestVacation(DateTime.Now, DateTime.Now.AddDays(10));
            //emp2.EndOfYearOperation();
            #endregion
            #region Sales & Board Memeber
            Department.Department dept = new Department.Department { DeptID = 1, DeptName = "IT" };
            Club.Club club = new Club.Club { ClubID = 10, ClubName = "Company Club" };
            Employee.Employee emp1 = new Employee.Employee()
            {
                employeeId = 1,
                Birthdate = new DateTime(1990, 1, 1),
                Vacationstock = 12
            };
            Employee.Employee emp2 = new Employee.Employee()
            {
                employeeId = 2,
                Birthdate = new DateTime(1985, 5, 15),
                Vacationstock = 8
            };
            SalesEmployee sp1 = new SalesEmployee()
            {
                employeeId = 1,
                Birthdate = new DateTime(1980, 1, 1),
                Vacationstock = 15,
                AcheviedTarget = 5000

            };
            BoardMember bm1 = new BoardMember()
            {
                employeeId = 2,
                Birthdate = new DateTime(1975, 1, 1),
                Vacationstock = 20,
                BoardPostion = "CEO"
            };

            dept.addstaff(emp1);
            dept.addstaff(emp2);
            dept.addstaff(sp1);
            dept.addstaff(bm1);

            club.Addmemeber(emp1);
            club.Addmemeber(emp2);
            club.Addmemeber(sp1);
            club.Addmemeber(bm1);

            Console.WriteLine("\n--- End of Year Operation ---");
            emp1.EndOfYearOperation();
            emp2.EndOfYearOperation();
            sp1.CheckTarget(100);
            sp1.EndOfYearOperation();
            bm1.EndOfYearOperation();

            Console.WriteLine("\n--- Board Member Resigns ---");
            bm1.Resign();

           


            #endregion
        }
    }
}
