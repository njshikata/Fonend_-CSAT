using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fonend.api.Department
{
    public class DepartmentNameDTO
    {
        public int Id { get; set; }
        public string FakeId { get; set; } // Cái ID đã ngụy trang Caesar
        public string Name { get; set; }
    }
}
