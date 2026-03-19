using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab_12;
using ClassLibrary1;
namespace Lab_12
{

    //public class NameComparer : IComparer
    //{
    //    public int Compare(object x, object y)
    //    {
    //        if (x is Transport t1 && y is Transport t2)
    //            return t1.Name.CompareTo(t2.Name);
    //        throw new ArgumentException("Некорректное сравнение");
    //    }
    //}
    public class WeightComparer : IComparer
    {
        public int Compare(object x, object y)
        {
            if (x is Transport t1 && y is Transport t2)
                return t1.Weight.CompareTo(t2.Weight);
            throw new ArgumentException("Некорректное сравнение");
        }
    }


}
