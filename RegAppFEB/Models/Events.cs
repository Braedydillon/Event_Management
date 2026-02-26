using System.ComponentModel.DataAnnotations;

namespace Registration.Models
{
    public class Events
    {
        [Key]
        public int Eventid { get; set; }

        public string title { get; set; }
    }
}
