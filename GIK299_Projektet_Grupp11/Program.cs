using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GIK299_Projektet_Grupp11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ordrar
            List<Order> orderList = new List<Order>();

            //Menyvariabler
            int menuState = (int)MenuState.MainMenu;

            

            //Skapar de olika tjänsterna
            string description = "En snabb genomgång för att cykeln ska vara säker att använda.\n- Säkerhetskontroll av ram, gaffel, hjul och bromsar.\n- Justering av bromsar.\n- Justering av växlar.\n- Kontroll och pumpning av däck.\n- Smörjning av kedja.";
            Service basicService = new Service("Basservice", 600, TimeSpan.FromMinutes(Service.BasicTime) , description);
            description = "Den vanliga årliga servicen. Allt i basservice, samt:\n- Rengörning av drivlina (kedja, kasett, drev).\n- Mätning av kedjeslitage.\n- Kontroll av bromsbelägg.\n- Riktning av hjul.\n -Justering av lagerspel i nav och styrlager.";
            Service standardService = new Service("Standarsservice", 1400, TimeSpan.FromMinutes(Service.StandardTime), description);
            description = "En grundlig service för cykel som används mycket. Allt i standarsservice, samt:\n- Drivlinan monteras av och rengörs.\n- Lagren i nav, styrlager och vevlager rengörs och får nytt fett.\n- Byte av växel- och bromsvajrar.\n- Luftning av hydraliska bromsar.\n- Tvätt av cykeln.";
            Service premiumService = new Service("Premiumservice", 2000, TimeSpan.FromMinutes(Service.PremiumTime), description);
            description = "Service av elsystemet. Gäller bara elcyklar.\n- Uppdatering av programvara för motor och display.\n- Avläsning av felkoder.\n- Diagnos av batteri.\n- Kontroll av kontakter och kablage.";
            Service eBikeService = new Service("Elcykeluppdatering", 500, TimeSpan.FromMinutes(Service.EBikeTime), description);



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

                        bool chosenEBikeInput = EBikeCheck();

                        var (chosenDate, chosenTime) = GetDate(Service.BasicTime);

                        chosenDate = chosenDate.Date.Add(chosenTime.ToTimeSpan());

                        //Skapa ordern i en lista
                        Order order = new Order(basicService, chosenDate, TimeSpan.FromMinutes(Service.BasicTime), chosenEBikeInput);
                        Console.WriteLine(order);
                        break;

                    case 2:
                        Console.WriteLine("Du har valt standardservice.");
                        chosenEBikeInput = EBikeCheck();

                        (chosenDate, chosenTime) = GetDate(Service.StandardTime);

                        chosenDate = chosenDate.Date.Add(chosenTime.ToTimeSpan());

                        //Skapa ordern i en lista
                        order = new Order(standardService, chosenDate, TimeSpan.FromMinutes(Service.StandardTime), chosenEBikeInput);
                        Console.WriteLine(order);
                        break;
                    case 3:
                        Console.WriteLine("Du har valt premiumservice.");
                        chosenEBikeInput = EBikeCheck();

                        (chosenDate, chosenTime) = GetDate(Service.PremiumTime);

                        chosenDate = chosenDate.Date.Add(chosenTime.ToTimeSpan());

                        //Skapa ordern i en lista
                        order = new Order(premiumService, chosenDate, TimeSpan.FromMinutes(Service.PremiumTime), chosenEBikeInput);
                        Console.WriteLine(order);
                        break;
                    case 4:
                        Console.WriteLine("Du har valt elcykelservice.");
                        

                        (chosenDate, chosenTime) = GetDate(Service.EBikeTime);

                        chosenDate = chosenDate.Date.Add(chosenTime.ToTimeSpan());

                        //Skapa ordern i en lista
                        order = new Order(eBikeService, chosenDate, TimeSpan.FromMinutes(Service.EBikeTime), false);
                        Console.WriteLine(order);
                        break;
                    case 5:
                        Console.WriteLine("Backa.");
                        break;
                    default:
                        break;
                }
            }

            userInput = Console.ReadLine();




        }
        //Metod för val om elcykel.
        private static bool EBikeCheck()
        {
            string eBikeInput = "";

            while (eBikeInput != "ja" && eBikeInput != "nej")
            {
                Console.Write("Är cykeln en elcykel? Skriv Ja/Nej: ");
                eBikeInput = Console.ReadLine().ToLower();
            }
            if (eBikeInput == "ja")
            {
                return true;
            }
            return false;

        }
        private static (DateTime, TimeOnly) GetDate(int duration)
        {
            //Skapar en lista med dagar som är möjliga att boka på.
            DateTime currentDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);

            List<DateTime> bookableDate = new List<DateTime>();
            for (int i = 0; i < 14; i++)
            {
                DateTime date = currentDate.AddDays(i);
                if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                {
                    continue;
                }

                bookableDate.Add(date);
            }
            DateTime chosenDate = new DateTime();
            string inputBookDate = "";
            int number = 0;
            while (int.TryParse(inputBookDate, out number) == false || number < 1 || number > bookableDate.Count)
            {
                Console.WriteLine("Välj en dag att boka:");

                for (int i = 0; i < bookableDate.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {bookableDate[i]:yyyy-MM-dd} {bookableDate[i].DayOfWeek} ");
                }
                inputBookDate = Console.ReadLine();
            }
            chosenDate = bookableDate[number - 1];

            //Lista ut lediga tider på den valda dagen
            List<TimeOnly> bookableTimes = new List<TimeOnly>();

            TimeOnly startTime = new TimeOnly(8, 0);
            double availableTimes = (9 * 60) / duration;

            for (int i = 0; i < availableTimes; i++)
            {
                TimeOnly currentTime = startTime.AddMinutes(i * duration);
                bookableTimes.Add(currentTime);
                Console.WriteLine(currentTime);
            }

            string inputBookTime = "";
            number = 0;
            TimeOnly chosenTime = new TimeOnly();
            while (int.TryParse(inputBookTime, out number) == false || number < 1 || number > bookableTimes.Count)
            {
                Console.WriteLine("Välj en tid:");

                for (int i = 0; i < bookableTimes.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {bookableTimes[i]}");

                }
                inputBookTime = Console.ReadLine();
            }
            chosenTime = bookableTimes[number - 1];

            return (chosenDate, chosenTime);
        }
    }
}
