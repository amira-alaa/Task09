using System.Text;
using Task09.Pro1;
using Task09.Pro2;
using Task09.Pro3;

namespace Task09
{
    internal class Program
    {
        public static void DiscountProcess(User user , decimal price , int quantity)
        {
            if (user != null)
            {
                Discount disc = user.GetDiscount();
                if (disc != null)
                {
                    decimal result = disc.GetDiscount(price, quantity);
                    Console.WriteLine($"Total discount = {disc.Name} and Final Price = {result}");
                }
                else Console.WriteLine("Not Discount applied");
            }
            else Console.WriteLine("Value is not Valid");
        }
        static void Main(string[] args)
        {
            #region Project 1
            #region 2
            //Point3D P = new Point3D(10, 10, 10);
            //Console.WriteLine(P.ToString());
            #endregion

            #region 3

            #region Point 1
            //int x, y, z;

            //Console.WriteLine("Enter Point1 :");

            #region Convert
            //try
            //{
            //    Console.Write("X = ");
            //    x = Convert.ToInt32(Console.ReadLine());
            //}
            //catch
            //{
            //    x = 0;
            //}
            //try
            //{
            //    Console.Write("Y = ");
            //    y = Convert.ToInt32(Console.ReadLine());
            //}
            //catch
            //{
            //    y = 0;
            //}
            //try
            //{
            //    Console.Write("Z = ");
            //    z = Convert.ToInt32(Console.ReadLine());
            //}
            //catch
            //{
            //    z = 0;
            //}
            #endregion

            #region TryParse
            //Console.Write("X = ");
            //int.TryParse(Console.ReadLine(), out x);
            //Console.Write("Y = ");
            //int.TryParse(Console.ReadLine(), out y);
            //Console.Write("Z = ");
            //int.TryParse(Console.ReadLine(), out z);
            #endregion

            #region Parse
            //try
            //{
            //    Console.Write("X = ");
            //    x = int.Parse(Console.ReadLine());
            //}
            //catch
            //{
            //    x = 0;
            //}
            //try
            //{
            //    Console.Write("Y = ");
            //    y = int.Parse(Console.ReadLine());
            //}
            //catch
            //{
            //    y = 0;
            //}
            //try
            //{
            //    Console.Write("Z = ");
            //    z = int.Parse(Console.ReadLine());
            //}
            //catch
            //{
            //    z = 0;
            //}
            #endregion

            //Point3D P1 = new Point3D(x, y, z);

            #endregion

            #region Point 2
            //int a, b, c;
            //Console.WriteLine("Enter Point2 :");

            #region TryParse
            //Console.Write("X = ");
            //int.TryParse(Console.ReadLine(), out a);
            //Console.Write("Y = ");
            //int.TryParse(Console.ReadLine(), out b);
            //Console.Write("Z = ");
            //int.TryParse(Console.ReadLine(), out c);
            #endregion

            #region Convert
            //try
            //{
            //    Console.Write("X = ");
            //    a = Convert.ToInt32(Console.ReadLine());
            //}
            //catch
            //{
            //    a = 0;
            //}
            //try
            //{
            //    Console.Write("Y = ");
            //    b = Convert.ToInt32(Console.ReadLine());
            //}
            //catch
            //{
            //    b = 0;
            //}
            //try
            //{
            //    Console.Write("Z = ");
            //    c = Convert.ToInt32(Console.ReadLine());
            //}
            //catch
            //{
            //    c = 0;
            //}
            #endregion

            #region Parse

            //try
            //{
            //    Console.Write("X = ");
            //    a = Convert.ToInt32(Console.ReadLine());
            //}
            //catch
            //{
            //    a = 0;
            //}
            //try
            //{
            //    Console.Write("Y = ");
            //    b = Convert.ToInt32(Console.ReadLine());
            //}
            //catch
            //{
            //    b = 0;
            //}
            //try
            //{
            //    Console.Write("Z = ");
            //    c = Convert.ToInt32(Console.ReadLine());
            //}
            //catch
            //{
            //    c = 0;
            //}

            #endregion

            //Point3D P2 = new Point3D(a, b, c);

            #endregion

            #endregion

            #region 4
            //if (P1 == P2) Console.WriteLine("P1 equal P2");
            //else Console.WriteLine("P1 not equal P2");
            #endregion

            #region 5 
            //Point3D[] PArr = new Point3D[] { P1, P2 };
            //Array.Sort(PArr);
            //foreach (var item in PArr)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 6
            //Point3D P3;
            //P3 = (Point3D)P1.Clone();
            //Console.WriteLine(P3);
            #endregion

            #endregion

            #region Project 2
            ////Maths maths = new Maths();  // invalid because i modify on class to be abstract class
            //Maths maths = new Operation();
            //Console.WriteLine($"Sum of two Numbers = {maths.Add(1, 2)}");
            //Console.WriteLine($"Subtract of two Numbers = {maths.Subtract(4, 2)}");
            //Console.WriteLine($"Multiply of two Numbers = {maths.Multiply(1, 2)}");
            //Console.WriteLine($"Devide of two Numbers = {maths.Divide(6, 2)}");
            #endregion

            #region Project 3
            //Console.Write("Enter Your Type (Regular , Premium or Guest) : ");
            //string? type = Console.ReadLine();
            //int quantity;
            //decimal price;
            //Console.WriteLine("Enter Some Details about Product :");
            //Console.Write("Enter Price : ");
            //decimal.TryParse(Console.ReadLine(), out price);
            //Console.Write("Enter Quantity : ");
            //int.TryParse(Console.ReadLine(), out quantity);

            //switch (type?.ToLower())
            //{
            //    case "regular":
            //        RegularUser RU = new RegularUser(type);
            //        DiscountProcess(RU , price , quantity);
            //        break;
            //    case "premium":
            //        PermiumUser PU = new PermiumUser(type);
            //        DiscountProcess(PU, price, quantity);
            //        break;
            //    case "guest":
            //        GuestUser GU = new GuestUser(type);
            //        DiscountProcess(GU, price, quantity);
            //        break;
            //    default:
            //        Console.WriteLine("InValid Type");
            //        break;
            //}
            #endregion
        }
    }
}
