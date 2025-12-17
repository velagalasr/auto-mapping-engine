namespace AutoMappingEngine.Models
{
    public class MappedClaim
    {
        public string OriginalLine { get; set; } = string.Empty;
        public ClaimRecord MappedFields { get; set; } = new ClaimRecord();
        public Dictionary<string, double> FieldConfidence { get; set; } = new Dictionary<string, double>();
        public double OverallConfidence { get; set; }
        public List<string> ValidationErrors { get; set; } = new List<string>();
        public string Action { get; set; } = string.Empty; // "Auto-Insert", "Insert + Audit", "Manual Review"
        public bool UsedLLM { get; set; } = false;
    }
}
