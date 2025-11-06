using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordProcessor.Core.Services
{
    public class DuplicateRemover
    {
        public static List<int> RemoveDuplicatesInefficient(List<int> list1, List<int> list2)
        {
            var result = new List<int>();

            // Add all from list1
            foreach (var item in list1)
            {
                result.Add(item);
            }

            // Add from list2, but check for duplicates (SLOW!)
            foreach (var item in list2)
            {
                bool isDuplicate = false;
                foreach (var existing in result) // This inner loop is the problem!
                {
                    if (existing == item)
                    {
                        isDuplicate = true;
                        break;
                    }
                }

                if (!isDuplicate)
                {
                    result.Add(item);
                }
            }

            return result;
        }

        public static List<int> RemoveDuplicatesEfficient(List<int> list1, List<int> list2)
        {
            IEnumerable<int> commonItems = list1.Intersect(list2);
            IEnumerable<int> uniqueList1 = list1.Except(commonItems);
            IEnumerable<int> uniqueList2 = list2.Except(commonItems);
            List<int> result = new List<int>();

            foreach (int item in uniqueList1) { 
                result.Add(item);
            }
            foreach (int item in uniqueList2)
            {
                result.Add(item);
            }

            return result;
 
        }

      
    }
}
