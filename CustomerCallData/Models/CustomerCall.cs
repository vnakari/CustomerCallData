using System.Text.Json.Serialization;

namespace CustomerCallData.Models
{
    public class CustomerCall
    {
       // public int Id { get; set; } // ✅ Primary key
        public int CustomerId { get; set; }

        public string? CompanyName { get; set; }
        public int DataSourceSequence { get; set; }

        public string? PBXVendor { get; set; }

        public DateTime CallDate { get; set; }
        public string CallDateFormatted => CallDate.ToString("MMM yyyy");


      //  [JsonIgnore]
        public DateTime CustomerCallDate { get; set; }

        public string CustomerCallDateFormatted => CustomerCallDate.ToString("dd/MM/yyyy HH:mm:ss");


        public string? MonthDate { get; set; }

        //  public DateTime StartCallDate { get; set; }
        // public DateTime EndCallDate { get; set; }

        public int? PreviousMonthCalls { get; set; }
        public string? Comment { get; set; }
        public Decimal TotalCalls { get; set; }


    }
}
