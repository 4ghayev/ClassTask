

Console.WriteLine();
Main users = new Main();
users.FindColorCode();


public enum ColorType
{
    RED,
    GREEN,
    BLUE,
    YELLOW
}

public class Main
{
    public void FindColorCode()
    {
        Console.WriteLine("Zehmet olmasa ColorType daxil edin");
        int a = -5;
        while (a < 0 || a >= 5)
        {
            a = Convert.ToInt32(Console.ReadLine());
            if (a < 5 && a >= 0)
            {
                break;
            }
            else
            {
                Console.WriteLine("Ededi duzgun daxil edin (1-4)");
            }
        }
        Console.WriteLine("Sizin daxil etdiyiniz code-a uygun Color");
        Console.WriteLine((ColorType)a);
    }
}
