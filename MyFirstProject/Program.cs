// See https://aka.ms/new-console-template for more information
using System;
using System.Net.Sockets;
namespace Day2DemoConsole;
public class Student
{
    int id;
    int age;
    string addr;
    public Student()
    {
        int id = 10;
        int age = 20;
        string addr = "megha";
    }
    public Student(int id,int age,string city)
    {
        this.id = id;
        this.age = age;
        addr = city;
    }
    public void displayDetails(Student s1)
    {
        System.Console.WriteLine();
    }
}
