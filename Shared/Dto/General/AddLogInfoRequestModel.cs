namespace Shared.Dto.General
{
    public class AddLogInfoRequestModel
    {
        public string PatientId { get; set; }
        public string ApiUrl { get; set; }
        public DateTime EventDate { get; set; }
        public string ErrorMessage { get; set; }
        public string MethodName { get; set; }
        public string RequestModel { get; set; }
    }
}
