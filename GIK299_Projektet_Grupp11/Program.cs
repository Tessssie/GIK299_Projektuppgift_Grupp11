using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GIK299_Projektet_Grupp11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Variabler och Set Up
            #region Tjänster
            //Skapar de olika tjänsterna
            string description = "En snabb genomgång för att cykeln ska vara säker att använda.\n- Säkerhetskontroll av ram, gaffel, hjul och bromsar.\n- Justering av bromsar.\n- Justering av växlar.\n- Kontroll och pumpning av däck.\n- Smörjning av kedja.";
            string shortDescription = "Grundläggande säkerhetskontroll med justering av bromsar och växlar, pumpning av däck och smörjning av kedjan.";
            Service basicService = new Service("Basservice", 600, TimeSpan.FromMinutes(Service.BasicTime), description, shortDescription);
            description = "Den vanliga årliga servicen. Allt i basservice, samt:\n- Rengörning av drivlina (kedja, kasett, drev).\n- Mätning av kedjeslitage.\n- Kontroll av bromsbelägg.\n- Riktning av hjul.\n -Justering av lagerspel i nav och styrlager.";
            shortDescription = "Årlig service med basservice, rengöring av drivlina, kontroll av kedja och bromsbelägg, hjulriktning samt lagerjustering.";
            Service standardService = new Service("Standarsservice", 1400, TimeSpan.FromMinutes(Service.StandardTime), description, shortDescription);
            description = "En grundlig service för cykel som används mycket. Allt i standarsservice, samt:\n- Drivlinan monteras av och rengörs.\n- Lagren i nav, styrlager och vevlager rengörs och får nytt fett.\n- Byte av växel- och bromsvajrar.\n- Luftning av hydraliska bromsar.\n- Tvätt av cykeln.";
            shortDescription = "Omfattande service som inkluderar allt i StandardService samt grundlig rengöring av drivlina och lager, vajerbyte, bromsluftning och cykeltvätt. Kostnad för vajrar tillkommer.";
            Service premiumService = new Service("Premiumservice", 2000, TimeSpan.FromMinutes(Service.PremiumTime), description, shortDescription);
            description = "Service av elsystemet. Gäller bara elcyklar.\n- Uppdatering av programvara för motor och display.\n- Avläsning av felkoder.\n- Diagnos av batteri.\n- Kontroll av kontakter och kablage.";
            shortDescription = "Service av elcykelns elsystem med programuppdatering, felkodsläsning, batteridiagnos och kontroll av kablage.";
            Service eBikeService = new Service("Elcykeluppdatering", 500, TimeSpan.FromMinutes(Service.EBikeTime), description, shortDescription);

            List<Service> serviceList = new List<Service> { basicService, standardService, premiumService, eBikeService };
            #endregion
            
            //Ordrar
            List<Order> orderList = new List<Order>();
            string orderPath = Path.Combine(AppContext.BaseDirectory, "Orders.csv");
            Console.WriteLine(orderPath); // Ta bort denna debug line senare

            int numberOfRows = File.ReadAllLines(orderPath).Length;
            
            for (int i = 1; i < numberOfRows; i++)
            {
                string[] rows = File.ReadAllLines(orderPath);
                string[] columns = rows[i].Split(',');
                Order order = new Order(columns, serviceList);
                orderList.Add(order);
            }

            //Menyvariabler
            int menuState = (int)MenuState.MainMenu;

            //Lager
            string warehousePath = Path.Combine(AppContext.BaseDirectory, "VerkstadsLager.csv");
            Console.WriteLine(warehousePath); // Ta bort denna debug line senare

            List<WarehouseItem> warehouse = new List<WarehouseItem>();

            numberOfRows = File.ReadAllLines(warehousePath).Length;

            for (int i = 1; i < numberOfRows; i++)
            {
                string[] rows = File.ReadAllLines(warehousePath);
                string[] columns = rows[i].Split(';');
                WarehouseItem item = new WarehouseItem(rows, columns);
                //Console.WriteLine(item);
            }
            #endregion

            #region Meny
            while (true)
            {
                #region Huvudmeny
                if (menuState == (int)MenuState.MainMenu)
                {
                    //Huvudmeny
                    Console.WriteLine();
                    Console.WriteLine("\nVälkommen till cykelverkstaden.\nVänligen välj ett alternativ nedan.");
                    Console.WriteLine($"{(int)MenuChoice.SelectRepairs}. Boka reparation");
                    Console.WriteLine($"{(int)MenuChoice.RepairInfo}. Visa servicemeny");
                    Console.WriteLine($"{(int)MenuChoice.StaffLogin}. Personalinloggning");
                    Console.WriteLine($"{(int)MenuChoice.Quit}. Avsluta program");
               
                    string userInput = Console.ReadLine();
                    int menuChoice = Convert.ToInt32(userInput);

                    //Switch för de olika menyvalen.
                    switch (menuChoice)
                    {
                        case (int)MenuChoice.SelectRepairs:
                            menuState = (int)MenuState.ServiceMenu;
                            break;
                        
                        case (int)MenuChoice.RepairInfo:
                            Console.WriteLine();
                            for (int i = 0; i < serviceList.Count; i++)
                            {
                                Console.WriteLine($"{serviceList[i].ServiceName}.\n{serviceList[i].Description}\n- Pris: {serviceList[i].Cost} kronor.\n\n ");
                            }
                            break;
                        
                        case (int)MenuChoice.StaffLogin:
                            menuState = (int)MenuState.StaffMenu;
                            break;
                        
                        case (int)MenuChoice.Quit:
                            return;
                            break;
                        default:
                            break;
                    }
                }
                #endregion
                #region Servicemenyn
                else if (menuState == (int)MenuState.ServiceMenu)
                {
                    Console.WriteLine();
                    Console.WriteLine("Här är alla de reparationer som erbjuds");
                    Console.WriteLine($"{(int)MenuChoice.BasicService}. Basservice");
                    Console.WriteLine($"{(int)MenuChoice.StandardService}. Standardservice");
                    Console.WriteLine($"{(int)MenuChoice.PremiumService}. Premiumservice");
                    Console.WriteLine($"{(int)MenuChoice.EBikeService}. Elcykelservice");
                    Console.WriteLine($"{(int)MenuChoice.BackServiceMenu}. Backa");
                    
                    string userInput = Console.ReadLine();
                    int menuChoice = Convert.ToInt32(userInput);

                    switch (menuChoice)
                    {
                        case (int)MenuChoice.BasicService:
                            Console.WriteLine("Du har valt basservice.");

                            bool chosenEBikeInput = EBikeCheck();

                            var (chosenDate, chosenTime, name, additionalInfo) = GetDate(Service.BasicTime, orderList);

                            chosenDate = chosenDate.Date.Add(chosenTime.ToTimeSpan());

                            //Skapar ordern
                            Order order = new Order(basicService, chosenDate, TimeSpan.FromMinutes(Service.BasicTime), chosenEBikeInput, name, additionalInfo);
                            //Console.WriteLine(order);

                            //Lägger ordern i en lista
                            orderList.Add(order);

                            order.ConfirmBooking();
                            
                            //menuState = (int)MenuState.MainMenu; //Tar användaren tillbaka till huvudmenyn.

                            //Kontroll för att objektet är i listan
                            for (int i = 0; i < orderList.Count; i++)
                            {
                                Console.WriteLine(orderList[i]);
                            }
                            break;

                        case (int)MenuChoice.StandardService:
                            Console.WriteLine("Du har valt standardservice.");
                            chosenEBikeInput = EBikeCheck();

                            (chosenDate, chosenTime, name, additionalInfo) = GetDate(Service.StandardTime, orderList);

                            chosenDate = chosenDate.Date.Add(chosenTime.ToTimeSpan());

                            //Skapar ordern
                            order = new Order(standardService, chosenDate, TimeSpan.FromMinutes(Service.StandardTime), chosenEBikeInput, name, additionalInfo);
                            //Console.WriteLine(order);

                            //Lägger ordern i en lista
                            orderList.Add(order);

                            order.ConfirmBooking();
                            
                            //menuState = (int)MenuState.MainMenu; //Tar användaren tillbaka till huvudmenyn.
                            break;
                        case (int)MenuChoice.PremiumService:
                            Console.WriteLine("Du har valt premiumservice.");
                            chosenEBikeInput = EBikeCheck();

                            (chosenDate, chosenTime, name, additionalInfo) = GetDate(Service.PremiumTime, orderList);

                            chosenDate = chosenDate.Date.Add(chosenTime.ToTimeSpan());

                            //Skapar ordern
                            order = new Order(premiumService, chosenDate, TimeSpan.FromMinutes(Service.PremiumTime), chosenEBikeInput, name, additionalInfo);
                            //Console.WriteLine(order);

                            //Lägger ordern i en lista
                            orderList.Add(order);

                            order.ConfirmBooking();
                            
                            //menuState = (int)MenuState.MainMenu; //Tar användaren tillbaka till huvudmenyn.
                            break;
                        case (int)MenuChoice.EBikeService:
                            Console.WriteLine("Du har valt elcykelservice.");

                            (chosenDate, chosenTime, name, additionalInfo) = GetDate(Service.EBikeTime, orderList);

                            chosenDate = chosenDate.Date.Add(chosenTime.ToTimeSpan());

                            //Skapar ordern
                            order = new Order(eBikeService, chosenDate, TimeSpan.FromMinutes(Service.EBikeTime), false, name, additionalInfo);
                            //Console.WriteLine(order);

                            //Lägger ordern i en lista
                            orderList.Add(order);

                            order.ConfirmBooking();
                            
                            //menuState = (int)MenuState.MainMenu; //Tar användaren tillbaka till huvudmenyn.
                            break;
                        case (int)MenuChoice.BackServiceMenu:
                            menuState = (int)MenuState.MainMenu;
                            break;
                        default:
                            break;
                    }
                }
                #endregion
                #region Personalmeny
                else if (menuState == (int)MenuState.StaffMenu)
                {
                    Console.WriteLine();
                    Console.WriteLine("Välkommen till Personal Portalen");
                    Console.WriteLine($"{(int)MenuChoice.TodaysOrders}. Dagens bokningar. ");
                    Console.WriteLine($"{(int)MenuChoice.ActiveOrders}. Aktiva bokningar. ");
                    Console.WriteLine($"{(int)MenuChoice.AllOrders}. Alla bokningar. ");
                    Console.WriteLine($"{(int)MenuChoice.WarehouseStatus}. Lagerstatus. ");
                    Console.WriteLine($"{(int)MenuChoice.BackStaffMenu}. Backa. ");
                    
                    string userInput = Console.ReadLine();
                    int menuChoice = Convert.ToInt32(userInput);

                    switch (menuChoice)
                    {
                        case (int)MenuChoice.TodaysOrders:
                            ShowTodaysBookings(orderList);
                            break;
                        case (int)MenuChoice.ActiveOrders:
                            ShowActiveBookings(orderList);
                            break;
                        case (int)MenuChoice.WarehouseStatus:
                            
                            break;
                        case (int)MenuChoice.AllOrders:
                            ShowAllBookings(orderList);
                            
                            
                            break;
                        case (int)MenuChoice.BackStaffMenu:
                            menuState = (int)MenuState.MainMenu;
                            break;
                        default:
                            break;
                    }
                }
                #endregion
            }
            #endregion
        }
        //Metod för kontroll om det är en elcykel.
        #region Create Order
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

        private static (DateTime, TimeOnly, string, string) GetDate(int duration, List<Order> orderList)
        {
            #region Välj Datum
            //Skapar lista med möjliga datum att boka på och denna section väljder datum.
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
            #endregion

            #region Välj Tid
            //Lista ut lediga tider på den valda dagen
            List<TimeOnly> bookableTimes = new List<TimeOnly>();
            TimeOnly startTime = new TimeOnly(8, 0);
            double availableTimes = (9 * 60) / duration;

            for (int i = 0; i < availableTimes; i++)
            {
                TimeOnly currentTime = startTime.AddMinutes(i * duration);
                bool availableTime = true;

                //Gå igenom listan med ordrar och kontrollerar så ingen redan uppbokad tid skrivs ut.
                foreach (Order order in orderList)
                {
                    DateTime endTime = order.OrderDate.Add(order.Duration);
                    DateTime newStartTime = chosenDate.Add(currentTime.ToTimeSpan());
                    DateTime newEndTime = newStartTime.AddMinutes(duration);

                    if (newStartTime < endTime && newEndTime > order.OrderDate)
                    {
                        availableTime = false;
                    }

                }
                if (availableTime)
                {
                    bookableTimes.Add(currentTime);
                    Console.WriteLine(currentTime);
                }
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
            #endregion
            
            //Skriv namn på kund
            Console.WriteLine("Skriv för och efternamn tack");
            string name = Console.ReadLine();

            //Skriv mer info
            Console.WriteLine("Finns det något mer reparatören behöver veta?");
            string additionalInfo = Console.ReadLine();


            return (chosenDate, chosenTime, name, additionalInfo);
        }
        #endregion
        private static void ShowTodaysBookings(List<Order> orderList)
        {
            Console.WriteLine("Dagens bokningar:");
            bool hasBookings = false;

            foreach (Order order in orderList)
            {
                if (DateTime.Today == order.OrderDate.Date)
                {
                    hasBookings = true;
                    Console.WriteLine(order);
                }

            }
            if (!hasBookings)
            {
                Console.WriteLine("Det finns inga bokningar idag.");
            }
        }
        private static void ShowAllBookings(List<Order> orderList)
        {
            if (orderList.Count <= 0)
            {
                Console.WriteLine("Det finns inga bokningar i systemet.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Alla bokningar:");
                for (int i = 0; i < orderList.Count; i++)
                {
                    Console.WriteLine($"{i+1}. {orderList[i]}");
                }
                
                EditBooking(orderList);
            }
        }
        
        private static void ShowActiveBookings(List<Order> orderList)
        {
            if (orderList.Count <= 0)
            {
                Console.WriteLine("Det finns inga bokningar i systemet.");
            }
            else
            {
                Console.WriteLine("Icke klara bokningar:");

                List<Order> filteredOrderList = new List<Order>();

                foreach (Order order in orderList)
                {
                    if (order.Status == OrderStatus.InProgress || order.Status == OrderStatus.NotStarted)
                    {
                        filteredOrderList.Add(order);
                    }
                }
                
                for (int i = 0; i < filteredOrderList.Count; i++)
                {
                    Console.WriteLine($"{i+1}. {filteredOrderList[i]}");
                }
                
                EditBooking(filteredOrderList);
            }
        }

        private static void EditBooking(List<Order> orderList)
        {
            Console.WriteLine("Välj order genom att skriva meny nummer eller skriv backa" );
            string userInput = Console.ReadLine();
            int orderChoice = 0;

            if (userInput.ToLower() == "backa" ||  userInput.ToLower() == "back")
            {
                return;
            }
            else if (int.TryParse(userInput, out orderChoice))
            {
                for (int i = 0; i <  orderList.Count; i++)
                {
                    if (i+1 == orderChoice)
                    {
                        while (userInput.ToLower() != "backa")
                        {
                            Console.WriteLine();
                            Console.WriteLine($"Order: {orderList[i]}");
                            Console.WriteLine($"Skriv Info | Ändra | Ta Bort | Kvitto | Backa");
                            
                            userInput = Console.ReadLine();

                            switch (userInput)
                            {
                                case "info":
                                    orderList[i].WriteOrderInfo();
                                    break;
                                
                                case "ändra":
                                    
                                    break;
                                
                                case "kvitto":
                                    
                                    break;
                                
                                case "ta bort":
                                    
                                    break;
                            }
                        }
                    }
                }
            }
        }
    }
}
