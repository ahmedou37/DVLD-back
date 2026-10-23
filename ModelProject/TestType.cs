
namespace ModelProject
{
    public class testType
    {
        public int TestTypeID { get; set; }
        public string TestTypeTitle { get; set; }
        public string TestTypeDescription { get; set; }
        public decimal TestTypeFees { get; set; }

        public testType() { }
        public testType(int TestTypeID, string TestTypeTitle , string TestTypeDescription , decimal TestFees)
        {
            this.TestTypeID = TestTypeID;
            this.TestTypeTitle = TestTypeTitle;
            this.TestTypeDescription = TestTypeDescription; 
            this.TestTypeFees = TestFees;
        }

    }
}
