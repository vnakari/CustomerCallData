using System.Text.Json.Serialization;

namespace CustomerCallData.Models
{
    public class CustomerLink
    {
  
      
        public int Id { get; set; }
        public string CompanyName { get; set; }

        [JsonIgnore]
        public DateTime PublishDateTime { get; set; }

        public string PublishDateTimeFormatted => PublishDateTime.ToString("MM/dd/yyyy HH:mm:ss");


        public string FTPUserName { get; set; }

        public string FTPPassword { get; set; }
        public string FTPDirectory { get; set; }

        public string FTPFileName { get; set; }

        public string Description { get; set; }

        public string URLLink { get; set; }


    }
}
