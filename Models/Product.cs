using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OliveBranchBakesProject.Models
{
    public class Product : MenuItem
    {
        public DateTime SeasonStart { get; set; }
        public DateTime SeasonEnd { get; set; }
    }
}

