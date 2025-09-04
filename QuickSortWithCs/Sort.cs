using HelperUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuickSortWithCs
{
    internal class Sort
    {
        public static List<T> QuickSort<T>(List<T> list) where T : IComparable<T>
        {
            if (list == null || list.Count == 0) return list;

            if (list.Count < 2) return list;

            var pivot = list[0];
            var less = list.Skip(1).Where(item => item.CompareTo(pivot) <= 0).ToList();
            var greater = list.Skip(1).Where(item => item.CompareTo(pivot) > 0).ToList();

            return QuickSort<T>(less).Union(new List<T>() { pivot }).Union(QuickSort(greater)).ToList();
        }


        
    }
}
