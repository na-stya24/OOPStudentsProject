using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace OOPStudentsProject
{
    class Program
    {
        static void Main(string[] args)
        {
            Student student2 = new Student("Kirill",56730978, 23);
            Student student3 = new Student("Vasia", 3267123, 22);

            // we calling to the SETTER METHOD of the class Student
            student2.SetStudentname("Gazila");
            student2.SetAge(26);
            //The origin function of class STUDENT
            student2.DisplayInformation();
            student3.DisplayInformation();
            // -- OUTPUT --
            /*The student creditials is: Name -> Gazila
              Id: 56730978
             Age: 26

            The student creditials is: Name -> Vasia
              Id: 3267123
             Age: 22*/

            // the BASIC method of class we can use all methods that bould in this class including POLEMORFIZM
            CollegaStudent st = new CollegaStudent("pithics", 56, "Tolik", 9082378, 19);
            //-- OUTPUT --
            /*Hello, dear Gysi
                Here is your current profession: math and ave grade: 100 */


            // POLEMORFIZM - The changed function(DisplayInformation)  --> by the HEIRS CLASS(CollegaStudent)
            // the COMPILERE look up to left side to Class, so we must use it only for POLIMORFIZM. And we cant use nother function from the HEIRS class only the functions that was in the STUDENT class
            Student colStudent = new CollegaStudent("mehaica", 80, "Vadim", 34236789, 20);
            Student colStudent2 = new CollegaStudent("math", 100, "Gysi", 3490874, 21);
            colStudent.DisplayInformation();
            colStudent2.DisplayInformation();
            // -- OUTPUT --
            /*  Hello, dear Tolik
                Here is your current profession: pithics and ave grade: 56

                Hello, dear Vadim
                Here is your current profession: mehaica and ave grade: 80*/
            // The following OUTPUT shows even through we gave to the CLASS method the parents variables it has shown only variables that we changed in function in CollageClass..

        }
    }

}
