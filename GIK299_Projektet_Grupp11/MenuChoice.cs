using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_Projektet_Grupp11
{
    public enum MenuChoice
    {
        //Huvudmeny
        SelectRepairs = 1,
        RepairInfo = 2,
        ViewHistory = 3,
        StaffLogin = 4,
        Quit = 5,
        
        //Reparationsmeny
        BasicService = 1,
        StandardService = 2,
        PremiumService = 3,
        EBikeService = 4,
        BackServiceMenu = 5,
        
        //Personalmeny
        TodaysOrders = 1,
        ActiveOrders = 2,
        AllOrders = 3,
        WarehouseStatus = 4,
        BackStaffMenu = 5,

    }
}
