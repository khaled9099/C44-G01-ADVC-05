using C44_G01_ADVC_05;
using System;

class Program
{
    static void Main()
    {
        Department dept = new Department() { DeptID = 1, DeptName = "IT" };
        Club club = new Club() { ClubID = 1, ClubName = "Sports" };

        Employee emp1 = new Employee() { EmpID = 1, BirthDate = new DateTime(1960, 1, 1), VacationStock = 5 };
        Salesperson emp2 = new Salesperson() { EmpID = 2, BirthDate = new DateTime(1990, 5, 20), VacationStock = 10, AchievedTarget = 50 };
        BoardMember bm = new BoardMember() { EmpID = 3, BirthDate = new DateTime(1950, 1, 1) };

        dept.AddStaff(emp1);
        dept.AddStaff(emp2);
        dept.AddStaff(bm);

        club.AddMember(emp1);
        club.AddMember(emp2);
        club.AddMember(bm);

        Console.WriteLine("\n-- Testing Vacation --");
        emp1.RequestVacation(DateTime.Now, DateTime.Now.AddDays(10));

        Console.WriteLine("\n-- Testing Retirement --");
        emp1.EndOfYearOperation();

        Console.WriteLine("\n-- Testing Salesperson Target --");
        emp2.CheckTarget(100);

        Console.WriteLine("\n-- Testing BoardMember Resignation --");
        bm.Resign();
    }
}
