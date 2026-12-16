using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_Projektet_Grupp11
{
    public enum MenuChoice
    {
        //Huvudmeny
        SelectRepairs = 1,
        ViewHistory = 2,
        StaffLogin = 3,
        Quit = 4,
        
        //Reparationsmeny
        BasicService = 1,
        StandardService = 2,
        PremiumService = 3,
        EBikeService = 4,
        Back_ServiceMenu = 5

    }
}
