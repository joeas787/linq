using ASSLINQ;

namespace ConsoleApp18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            var r = ListGenerators.ProductList.Where(p => p.UnitsInStock == 0);
            var r1 = ListGenerators.ProductList.Where(p => p.UnitsInStock == 0&&p.UnitPrice>3);
            String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var r2 = Arr.Where((p, i) => p.Length < i);
            var r3 =ListGenerators.ProductList.Where(p=>p.UnitsInStock==0).First();
            var r4 = ListGenerators.ProductList.Where(p => p.UnitPrice > 1000).FirstOrDefault();//fristordefault if got match return null
            int[] Arr1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var r5 =Arr1.Where(p=>p>5).Skip(1).First();
           
          
           //foreach (var rr in r1)
              //  Console.WriteLine(rr);
        }
    }
}
