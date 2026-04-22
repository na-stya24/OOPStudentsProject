using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace OOPStudentsProject
{
    // CollegaStudent: Student => here the class student is PARENT CLASS and the class CollageStudent is HEIR CLASS(בן\היורש ממחלקת האב)
    internal class CollegaStudent: Student
    {
        // here we use PRIVATE because we dont want to use this methodes in another  heir classes
        private string profession {  get; set; }
        private int avaregeGrade { get; set; }

        public CollegaStudent(string profession, int avaregeGrade,string studentName, int studentId, int age):base(studentName,studentId,age)
        {
            this.profession = profession;
            this.avaregeGrade = avaregeGrade;
        }
        public override void DisplayInformation()
        {
            //  if I will do that ->base.DisplayInformation(); in such way this function will alway dicplay the information from STUDENT class
            Console.WriteLine($"Hello, dear {studentName}\n" +
                $" Here is your current profession: {this.profession} and ave grade: {this.avaregeGrade} ");
        }
    }
}
