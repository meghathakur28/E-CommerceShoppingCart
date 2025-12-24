using System;

namespace Day4
{
    public class Employee {
        #region Properties
        public int EmployeeId { get;set;  }             
        public string Name { get;set; } 
        public int BasicSal { get;set; }
        #endregion

        public int CalculateSalary(int sal)
        {
            int mySal = 0;
            //netSalary  = Salary+HRA+TA+DA-PF
            mySal = sal + 15000 + 3000 + 1500 - 2500;
            return mySal;
        }

    }


}