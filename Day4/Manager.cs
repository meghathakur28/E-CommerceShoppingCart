using System;
namespace Day4
{
    public class Manager: Employee
    {
        public int MgrID {  get; set; }
        public string Incentive { get; set; }
        public int CalculateSalary(int sal)
        {
            int mySal = 0;
            //netSalary  = Salary+HRA+TA+DA-PF
            mySal = sal + 35000 + 12000 + 4500 - 8500;
            return mySal;
        }
    }
}