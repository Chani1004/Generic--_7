using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generic
{
    internal class Swap<T>
    {
       private T[] arr;
        public Swap(T[] arr)
            { this.arr = arr; }
        public void Swap1( int i, int j)
        {
            if (i < 0 || i >= arr.Length || j < 0 || j >= arr.Length)
            {
                Console.WriteLine("אינדקס מחוץ לגבולות המערך");
                return;
            }
            else
            {
                T temp;
                temp = arr[i];
                arr[i] = arr[j];
                arr[j] = temp;
            }
        }
    }
}
