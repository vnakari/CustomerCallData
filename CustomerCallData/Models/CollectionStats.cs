namespace CustomerCallData.Models
{
    public class CollectionStats
    {
     //   public decimal Sequence { get; set; }
     //   public byte Invalid { get; set; }

        public int CustomerID { get; set; }

        public string Company { get; set; }
     
        public string DataSourceName { get; set; }

        //  public DateTime StartCallDate { get; set; }
        // public DateTime EndCallDate { get; set; }

        public string DataSourceTypeDesc { get; set; }

        public string PBXVendor { get; set; }

        public int MinsSinceCall { get; set; }

        public DateTime LastCall { get; set; }
        public string Settings { get; set; }
        public string Settings2 { get; set; }

        public float InstalledVersion { get; set; }

        public int InstalledBuild { get; set; }




    }
}
