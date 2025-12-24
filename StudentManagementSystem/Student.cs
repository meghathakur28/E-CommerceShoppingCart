using System;

namespace StudentManagementSystem
{
    public class Student
    {
        
        int rollNo;
        int phy;
        int maths;
        int chem;
        int total;
        float per;

        //CLR properties
        public int RollNo
        {
            set
            {
                rollNo = value;
            }
            get
            {
                return rollNo;
            }
        }
        //Auto implicit property
        public string Name { get; set; }
        public string Addr{get; set;}
        public int Total 
        {
            get
            {
                return total;
            }
            set
            {
                total = value;
            }
        }
        public float Per
        {
            get
            {
                return per;
            }
            set
            {
                per = value;
            }
        }

        public int Phy
        {
            get
            {
                return phy;
            }
            set
            {
                if(value >=0&&value <=100)
                {
                    phy = value;
                }
                else
                {
                    //phy = 0;
                    throw new InvalidMarksException("Invalid Marks");
                }
            }
        }
        public int Chem
        {
            get
            {
                return chem;
            }
            set
            {
                if (value >= 0 && value <= 100)
                {
                    chem = value;
                }
                else
                {
                    throw new InvalidMarksException("Invalid Marks");
                    //chem = 0;
                }
            }
        }
        public int Maths
        {
            get
            {
                return maths;
            }
            set
            {
                if (value >= 0 && value <= 100)
                {
                    maths = value;
                }
                else
                {
                    throw new InvalidMarksException("Invalid Marks");
                    //maths = 0;
                }
            }
        }
    }
    public class InvalidMarksException : Exception
    {
        public InvalidMarksException()
        {
        }

        public InvalidMarksException(string message) : base(message)
        {
        }
    }
}