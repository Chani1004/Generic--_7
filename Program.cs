using System;
namespace Generic
{
    internal class Program
    {
        public static void printm<T>(T obg)
        {
           Console.WriteLine(string.Join(", ", obg));
        }
        /*שאלתי את קלוד אם עשיתי נכון אז הוא אמר שאולי עדיף ככה
          ...לא יודעת אם למדנו את זה 
          public static void printm<T>(T obg)
{
    if (obg is System.Collections.IEnumerable items && obg is not string)
    {
        Console.WriteLine(string.Join(", ", items.Cast<object>()));
    }
    else
    {
        Console.WriteLine(obg);
    }
}*/
        static void Main(string[] args)
        {
            printm("chani");
            int[]arr1 = { 1, 2, 3, 4, 5 };
             string [] arr2 = { "chani", "miri", "yosi", "david", "tovi" };
            Swap<int> s1 = new Swap<int>(arr1);
            s1.Swap1(4, 3);
            Swap<string> s2 = new Swap<string>(arr2);
            s2.Swap1(1, 3);
            Console.WriteLine(string.Join(",", arr1));
            Console.WriteLine(string.Join(",", arr2));
        }
    }
}
