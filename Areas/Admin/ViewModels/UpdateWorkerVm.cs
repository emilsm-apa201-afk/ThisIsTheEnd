namespace NewEvent.Areas.Admin.ViewModels
{
    public class UpdateWorkerVm
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}
