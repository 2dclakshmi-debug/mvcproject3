using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace mvcproject3.Models
{
    public class Employee
    {
        [Key]
        public int EmpId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string department { get; set; }
        [EmailAddress(ErrorMessage="please enter valid email id")]
        public string Email { get; set; }
        [Required]

        public double salary { get; set; }
        [DataType(DataType.Date)]
        public DateTime Joindate { get; set; }
    }
}