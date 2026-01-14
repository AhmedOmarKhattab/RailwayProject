using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Railways.Models
{
    public class bookModel
    {
        public int Id { get; set; }
        public string tripName { get; set; }
        public string childprice { get; set; }
        public string adultchild { get; set; }
        public string time { get; set; }
        public string date { get; set; }

        public string email { get; set; }
        public string mess { get; set; }

        public string name { get; set; }
        public Nullable<int> adultage { get; set; }
        public Nullable<int> kideage { get; set; }
        public Nullable<int> availableadultno { get; set; }
        public Nullable<int> availablekideno { get; set; }
        public String People_determination { get; set; }
        public string idcard { get; set; }
        public Nullable<int> tripid { get; set; }
        public string phone { get; set; }
    }
}