namespace NewEvent.Areas.Admin.ViewModels
{
    public class CreateWorkerVm
    {
        public string Name { get; set; }
        public string Designation {  get; set; }
        public IFormFile ImageFile { get; set; }
    }
}
