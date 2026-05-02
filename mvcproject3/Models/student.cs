using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace mvcproject3.Models
{
    public class student
    {
        [Key]
        public int stdid { get; set; }
        [Required,StringLength(50)]
        public string name { get; set; }
        [Range(18,60)]
        public int age { get; set; }
        [EmailAddress(ErrorMessage ="Please enter valid email")]
        public string Email { get; set; }
        [DataType(DataType.Date)]
        public DateTime Enrolmentdate {  get; set; }


    }
}