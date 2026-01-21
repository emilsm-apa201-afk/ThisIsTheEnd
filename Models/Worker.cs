using NewEvent.Models.Base;

namespace NewEvent.Models
{
    public class Worker : BaseEntity
    {
        public string Image { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }
    }
}
