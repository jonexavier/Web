using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRUD_API.Models
{
    [Table("EmpDetails")]
    public class EmpDetails
    {
        [Key]
        public int EmpID { get; set; }

        public string EmpName { get; set; }
        public string Department { get; set; }

        public decimal Salary { get; set; }

        public DateTime JoiningDate { get; set; }
    }
}
