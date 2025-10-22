using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace WhereHouseManagmentSystemApi
{
    public interface IEntityPrimeryPropertis
    {
        int Id { get; set; }
        string Name { get; set; }
        string Type  {get; set;}
    }
}

