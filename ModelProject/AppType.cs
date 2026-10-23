
namespace ModelProject
{
    public class AppType
    {
        public int ApplicationTypeID { get; set; }
        public string ApplicationTypeTitle { get; set; }
        public decimal ApplicationFees { get; set; }

        public AppType() { }
        public AppType(int ApplicationTypeID ,string ApplicationTypeTitle, decimal ApplicationFees)
        {
            this.ApplicationTypeID= ApplicationTypeID;
            this.ApplicationTypeTitle = ApplicationTypeTitle;
            this.ApplicationFees = ApplicationFees;
        }
        
    }
}
