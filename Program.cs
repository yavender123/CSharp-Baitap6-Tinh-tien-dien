using System;
class Bai6
{
    static void Main(string[] args)
    {
        //Opening
        Console.WriteLine($"Hello!");

        //Nhap so dien va tinh tien theo quy tac
        Console.WriteLine($"Tong so tieu thu: ");
        int kWh = int.Parse(Console.ReadLine()!);

        double tien;
        {
            if (kWh <= 50)
            {
                tien = kWh * 1500;
            }
            else if (kWh <= 100)
            {
                tien = 50 * 1500+ (kWh - 50) * 2500;
            }
            else
            {
                tien = 50 * 1500 + 50 * 2000 + (kWh - 100) * 2500;
            }

            //Tien dien phai tra
            Console.WriteLine($"Tien dien phai tra: {tien} VND");
        }
    }
}