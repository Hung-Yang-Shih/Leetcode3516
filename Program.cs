// See https://aka.ms/new-console-template for more information

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("請輸入x的數字");
        int a = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("請輸入y的數字");
        int b = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("請輸入z的數字");
        int c = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("結果是");
        Console.WriteLine(FindClosest(a, b, c));
        int FindClosest(int x, int y, int z)
        {
            //1.輸入
            //先算 x與y到z的距離
            int dX = x - z;
            int dY = y - z;


            //2.處理
            //距離的絕對值
            if (dX < 0) dX = -dX;
            if (dY < 0) dY = -dY;

            //3.輸出
            if (dX < dY)
            {
                return 1;
            }
            else if (dX > dY)
            {
                return 2;
            }
            else
            {
                return 0;
            }


        }






    }
}