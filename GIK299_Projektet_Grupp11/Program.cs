namespace GIK299_Projektet_Grupp11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int menuState = (int)MenuState.MainMenu;


            Console.WriteLine("Välkommen till cykelverkstaden.\nVänligen välj ett alternativ nedan.");
            Console.WriteLine($"{(int)MenuChoice.SelectRepairs}. Välj reparation");
            Console.WriteLine($"{(int)MenuChoice.ViewHistory}. Se historik");
            Console.WriteLine($"{(int)MenuChoice.StaffLogin}. Personalinloggning");
            Console.WriteLine($"{(int)MenuChoice.Quit}. Avsluta program.");
            string userInput = Console.ReadLine();
            int menuChoice = Convert.ToInt32(userInput);


            switch (menuChoice)
            {
                case (int)MenuChoice.SelectRepairs:
                    menuState = (int)MenuState.ServiceMenu;

                    break;
                case 2:

                    break;

                default:
                    break;
            }

            if (menuState == (int)MenuState.ServiceMenu)
            {
                Console.WriteLine("Här är alla de reparationer som erbjuds");
                Console.WriteLine($"{(int)MenuChoice.BasicService}. Bas service.");
                Console.WriteLine($"{(int)MenuChoice.StandardService}. Standard service.");
                Console.WriteLine($"{(int)MenuChoice.PremiumService}. Premium service.");
                Console.WriteLine($"{(int)MenuChoice.EBikeService}. Elcykel service.");
                Console.WriteLine($"{(int)MenuChoice.Back_ServiceMenu}. Backa.");
                userInput = Console.ReadLine();
                menuChoice = Convert.ToInt32(userInput);

                switch (menuChoice)
                {
                    case 1:
                        Console.WriteLine("Du har valt bas service.");
                        break;

                    case 2:
                        Console.WriteLine("Du har valt standardservice.");
                        break;
                    case 3:
                        Console.WriteLine("Du har valt premium service.");
                        break;
                    case 4:
                        Console.WriteLine("Du har valt elcykel service.");
                        break;
                    case 5:
                        Console.WriteLine("Backa.");
                        break;
                    default:
                        break;
                }
            }

            userInput = Console.ReadLine();

            //T

        }
    }
}
