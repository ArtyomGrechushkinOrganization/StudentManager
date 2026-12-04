using Newtonsoft.Json;

namespace Database.Models
{
    public class FindWord
    {
        public string Id { get; set; }
        public int StudentId { get; set; }

        [JsonIgnore] public Student Student { get; set; } = null!;
    }
}
