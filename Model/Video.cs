using System.ComponentModel.DataAnnotations;

namespace VideoGame.Model
{
    public class Video
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Game { get; set; }

        public string Role { get; set; }


    }
}
