namespace GIK299_Projektet_Grupp11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int menuState = (int)MenuState.MainMenu;

         

            //Skapar de olika tjänsterna
            string description = "En snabb genomgång för att cykeln ska vara säker att använda.\n- Säkerhetskontroll av ram, gaffel, hjul och bromsar.\n- Justering av bromsar.\n- Justering av växlar.\n- Kontroll och pumpning av däck.\n- Smörjning av kedja.";
            Service basicService = new Service("Basservice", 600, 30, description);
            description = "Den vanliga årliga servicen. Allt i basservice, samt:\n- Rengörning av drivlina (kedja, kasett, drev).\n- Mätning av kedjeslitage.\n- Kontroll av bromsbelägg.\n- Riktning av hjul.\n -Justering av lagerspel i nav och styrlager.";
            Service standardService = new Service("Standarsservice", 1400, 60, description);
            description = "En grundlig service för cykel som används mycket. Allt i standarsservice, samt:\n- Drivlinan monteras av och rengörs.\n- Lagren i nav, styrlager och vevlager rengörs och får nytt fett.\n- Byte av växel- och bromsvajrar.\n- Luftning av hydraliska bromsar.\n- Tvätt av cykeln.";
            Service premiumService = new Service("Premiumservice", 2000, 90, description);
            description = "Service av elsystemet. Gäller bara elcyklar.\n- Uppdatering av programvara för motor och display.\n- Avläsning av felkoder.\n- Diagnos av batteri.\n- Kontroll av kontakter och kablage.";
            Service eBikeService = new Service("Elcykeluppdatering", 500, 30, description);



            //Mainmeny
            Console.WriteLine("Välkommen till cykelverkstaden.\nVänligen välj ett alternativ nedan.");
            Console.WriteLine($"{(int)MenuChoice.SelectRepairs}. Välj reparation");
            Console.WriteLine($"{(int)MenuChoice.ViewHistory}. Se historik");
            Console.WriteLine($"{(int)MenuChoice.StaffLogin}. Personalinloggning");
            Console.WriteLine($"{(int)MenuChoice.Quit}. Avsluta program.");
            string userInput = Console.ReadLine();
            int menuChoice = Convert.ToInt32(userInput);


            //Switch för de olika menyvalen.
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
                Console.WriteLine($"{(int)MenuChoice.BasicService}. Basservice.");
                Console.WriteLine($"{(int)MenuChoice.StandardService}. Standardservice.");
                Console.WriteLine($"{(int)MenuChoice.PremiumService}. Premiumservice.");
                Console.WriteLine($"{(int)MenuChoice.EBikeService}. Elcykelservice.");
                Console.WriteLine($"{(int)MenuChoice.Back_ServiceMenu}. Backa.");
                userInput = Console.ReadLine();
                menuChoice = Convert.ToInt32(userInput);

                switch (menuChoice)
                {
                    case 1:
                        Console.WriteLine("Du har valt basservice.");
                        string eBikeInput = "";
                        while (eBikeInput != "ja" && eBikeInput != "nej")
                        {
                            Console.Write("Är cykeln en elcykel? Skriv Ja/Nej: ");
                            eBikeInput = Console.ReadLine();
                        }
                        int dayInput = 0;

                        while (!(dayInput >= 1 && dayInput <= 10))
                        {
                            Console.Write("Välj dag. Skriv 1 - 10.");
                            Console.WriteLine("Denna vecka:");
                            Console.WriteLine($"- 1. Måndag.");
                            Console.WriteLine($"- 2. Tisdag.");
                            Console.WriteLine($"- 3. Onsdag.");
                            Console.WriteLine($"- 4. Torsdag.");
                            Console.WriteLine($"- 5. Fredag.");
                            Console.WriteLine($"\nNästa vecka:");
                            Console.WriteLine($"- 6. Måndag");
                            Console.WriteLine($"- 7. Tisdag.");
                            Console.WriteLine($"- 8. Onsdag.");
                            Console.WriteLine($"- 9. Torsdag.");
                            Console.WriteLine($"- 10. Fredag.");

                            dayInput = int.Parse(Console.ReadLine());

                        }





                        break;

                    case 2:
                        Console.WriteLine("Du har valt standardservice.");
                        break;
                    case 3:
                        Console.WriteLine("Du har valt premiumservice.");
                        break;
                    case 4:
                        Console.WriteLine("Du har valt elcykelservice.");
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
