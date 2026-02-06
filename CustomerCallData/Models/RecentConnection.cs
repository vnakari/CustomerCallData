namespace CustomerCallData.Models
{
    public class RecentConnection
    {

        public int Sequence { get; set; }
        public bool Invalid { get; set; }

        public int ID { get; set; }

        public string Company { get; set; }
        public DateTime Date_Time { get; set; }

        //  public DateTime StartCallDate { get; set; }
        // public DateTime EndCallDate { get; set; }

        public string Status { get; set; }
      

    }
}
