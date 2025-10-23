using System;
//class Program
//{
  // static void Main()
 // {
 //   Console.WriteLine("Введіть перше число");
 //   double a = Convert.ToDouble(Console.ReadLine());
//    Console.WriteLine("Введіть друге число");
//    double b = Convert.ToDouble(Console.ReadLine());
 //   Console.WriteLine("Введіть третє число");
 //   double c = Convert.ToDouble(Console.ReadLine());
 //   double average = (a + b + c) / 3;
 //   Console.WriteLine(average);
//} 
//}

/*class Program
{
  static void Main(){
    Console.WriteLine("Введіть a");
    double a = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Введіть b");
    double b = Convert.ToDouble(Console.ReadLine());
    if (a == 0)
    {
      if (b == 0)
      {
        Console.WriteLine("Невірно");
      }
    }
    else
    {


      double x = -b / a;
      Console.WriteLine(x);
    }
  }
}
*/
//class Program
//{
 /* static void Main()
  {
    Console.WriteLine("Введіть число ");
    double c =Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Введіть ступінь");
    double d = Convert.ToDouble(Console.ReadLine());
    double result  = Math.Pow(c, d);
    Console.WriteLine(result);
  }
}
 */
 class Program
{
  static void Main()
  {
    Console.WriteLine("Введіть відсоток");
    double P = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Введіть число");
    double N = Convert.ToDouble(Console.ReadLine());
    double value = N * P / 100;
    Console.WriteLine(value);
  }
}
