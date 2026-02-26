using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Registration.Models
{
    public class Roles
    {
        [Key]
        public int id { get; set; }

        public string name { get; set; }

        public string role { get; set; }

        // 1. Store the ID of the Event the user selects
        [Required(ErrorMessage = "Please select an event.")]
        public int Eventid { get; set; }

        // 2. Navigation property connecting to the Events class
        [ForeignKey("Eventid")]
        public Events Event { get; set; }
    }
}