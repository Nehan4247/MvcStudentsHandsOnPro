using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Students
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public string Class { get; set; }

        public string Section { get; set; }

        public int marks { get; set; }
    }
}
