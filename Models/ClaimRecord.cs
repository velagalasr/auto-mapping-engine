namespace AutoMappingEngine.Models
{
    public class ClaimRecord
    {
        public string claim_number { get; set; } = string.Empty;
        public string policy_number { get; set; } = string.Empty;
        public string loss_date { get; set; } = string.Empty;
        public string claim_amount { get; set; } = string.Empty;
        public string state { get; set; } = string.Empty;
        public string status { get; set; } = string.Empty;
        public string line_of_business { get; set; } = string.Empty;
        public string claimant_name { get; set; } = string.Empty;
    }
}
