using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace OOPStudentsProject
{
    internal class Student
    {
        // here we use PROTECTED because we want to use this methodes in another heir classes
        // we specificly use those methods in COLLEGESTUDENT class
        protected string studentName;
        protected int studentId { get;  private set; }
        protected int age;

        //  the new method -> { get; set; };
        // the old one -> public string GetStudentName() => this.studentName;
        // or public void SetStudentName(string name) => this.studentName = name;

        public Student(string studentName, int studentId, int age)
        {
            this.studentName = studentName;
            this.studentId = studentId;
            this.age = age;
        }

        // we need to write the full GET/SET if the variables are not public(if they ARE PROTECTED/PRIVATE)
        public void SetStudentname(string name)
        {
            this.studentName = name;
        }
        public void SetAge(int Nage)
        {
            this.age = Nage;
        }
        public string GetStudetnName()
        {
            return this.studentName;
        }
        public int GetAge()
        {
            return this.age;
        }

        // we use VIRTUAL function because we want to use it in another way in the heir's(ירשן\בן) class. 
        // if we use this method in the parent class, we might/prefer to change(לדרוס) this function in the heir's class
        // using OVERRIDE method according to the rules of another class
        public virtual void DisplayInformation()
        {
            Console.WriteLine(
                $"The student creditials is: Name -> {this.studentName}\n  Id: {studentId}\n Age: {this.age}\n");
        }
        // how to create TUPLE if it will hold the unknown variables(such as studentId), we need to pass to function variables already as a TUPLE
        public (string studentName, int studentId, int age) GetStudentInfo()
        {
            var student = (this.studentName, this.studentId, this.age);
            return student;
            // We also can create the TUPLE in another way but only if we want to create variables:
            //(1) var s = ("d", 7);
            //(2) (string, int) s = ("f", 6);
            // (3) 

        }



    }
}
