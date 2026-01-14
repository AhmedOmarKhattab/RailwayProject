using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Railways.Models;

namespace Railways.Models
{
    public class allproject
    {
        public string email { get; set; }
        public string name { get; set; }
        public string password { get; set; }
        public string tripName { get; set; }

        public string nationality { get; set; }
        public string phone { get; set; }
        public List<triplist> triplists { get; set; }
        public List<booklist> booklists { get; set; }
        public List<guidList> guidLists { get; set; }

    }
}