using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPStudentsProject
{
    // INTERFACE => מגדיר קבוצה של פונקציות ללא מימוש רק החתימה, על המחלקות שיורשות ממנה לממש את הפונקציות אלה
    internal interface IPersone
    {
        public void DisplayInformation(); // this function will be used by another classes witch is haired from this class
    }
}
