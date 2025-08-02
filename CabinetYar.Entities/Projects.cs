using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CabinetYar.Entities
{
    public class Project
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }

        // ارتباط برعکس (اختیاری)
        public Customer? Customer { get; set; }
    }
}
