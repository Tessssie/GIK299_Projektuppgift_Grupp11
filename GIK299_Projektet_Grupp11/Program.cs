namespace GIK299_Projektet_Grupp11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Välkommen till cykelverkstaden.\nVänligen välj ett alternativ nedan.");
            Console.WriteLine($"{(int)MenuChoice.SelectRepairs}. Välj reparation");
            Console.WriteLine($"{(int)MenuChoice.ViewHistory}. Se historik");
            Console.WriteLine($"{(int)MenuChoice.StaffLogin}. Personalinloggning");
            Console.WriteLine($"{(int)MenuChoice.Quit}. Avsluta program.");
            string userInput = Console.ReadLine();
            int menyChoice = Convert.ToInt32(userInput);

            if (menyChoice == (int)MenuChoice.SelectRepairs)
            {
                Console.WriteLine("Här är alla de reparationer som erbjuds");
                Console.WriteLine($"{(int)MenuChoice.BasicService}. Bas service.");
                Console.WriteLine($"{(int)MenuChoice.StandardService}. Standard service.");
                Console.WriteLine($"{(int)MenuChoice.PremiumService}. Premium service.");
                Console.WriteLine($"{(int)MenuChoice.EBikeService}. Elcykel service.");
                Console.WriteLine($"{(int)MenuChoice.Back_ServiceMenu}. Backa.");
            }
        }
    }
}
