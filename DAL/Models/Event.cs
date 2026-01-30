using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Event
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EventId {  get; set; }

        [Required]
        [MaxLength(25)]
        public string Name {  get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required, MaxLength(50)]
        public string Type { get; set; }

        [Required]
        [MaxLength(50)]
        public string Location {  get; set; }

        [Required]
        public int Budget {  get; set; }
    }
}
