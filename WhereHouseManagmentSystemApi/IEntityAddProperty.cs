using System;
using System.Collections.Generic;


namespace WhereHouseManagmentSystemApi
{
    public interface IEntityAddProperty
    {
        int Quantity {get; set;}
        
        decimal UnitValue {get; set;}
    }
}

