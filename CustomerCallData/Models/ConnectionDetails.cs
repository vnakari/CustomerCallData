namespace CustomerCallData.Models
{
    public class ConnectionDetails
    {

        public decimal Sequence { get; set; }
        public byte Invalid { get; set; }

        public int CustomerID { get; set; }

        public string CompanyName { get; set; }
        public string CdKey { get; set; }

        public string DataSourceName { get; set; }

        //  public DateTime StartCallDate { get; set; }
        // public DateTime EndCallDate { get; set; }

        public string DataSourceTypeDesc { get; set; }

        public string PBXVendor { get; set; }

        public int ConnectionError1 { get; set; }
        public int ConnectionError2 { get; set; }
        public int ConnectionError3 { get; set; }


        public DateTime LastSuccessfulConnect { get; set; }

        public DateTime LastFailedConnect { get; set; }
        public string OSName { get; set; }
        public string OSBuild { get; set; }















    }
}
