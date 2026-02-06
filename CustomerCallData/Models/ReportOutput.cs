namespace CustomerCallData.Models
{
    public class ReportOutput
    {
        public int Id { get; set; }
        public string Company { get; set; }
        public DateTime DateTime { get; set; }
        public string Note { get; set; }
        public string Description { get; set; }
        public string Source { get; set; }
        public string Client { get; set; }
        public string UserComputer { get; set; }
        public string OsUser { get; set; }

        public double Version { get; set; }   // FLOAT

        public int Build { get; set; }        // INT

        public DateTime Expires { get; set; }
        public string OsName { get; set; }

        public double OsVersion { get; set; } // FLOAT

        public int OsBuild { get; set; }      // INT

        public string OsServicePack { get; set; }
    }

}
