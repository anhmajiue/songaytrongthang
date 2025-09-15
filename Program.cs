using System.Text;

namespace tinhsongaytrongthang
{
    internal class Program
    {
        static void Main()
        {
            
            Console.Write("Nhap thang (1-12): ");
            int month = Convert.ToInt32(Console.ReadLine());
           
            switch (month) 
            {   case 2:
                    Console.WriteLine("thang {0} co 28 hoac 29 ngay", month);
                break;
                case 4:
                case 6:
                case 9:
                case 11: 
                    Console.WriteLine("thang {0} co 30 ngay", month); 
                break;
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12: 
                    Console.WriteLine("thang {0} co 31 ngay", month); 
                break;
                default:
                    Console.WriteLine("Khong phai thang trong nam");
                break;

            }
        }
    }
}
