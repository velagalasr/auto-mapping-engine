using System.Text.RegularExpressions;
using System.Globalization;

namespace AutoMappingEngine.Services
{
    public class FieldClassifier
    {
        private static readonly string[] ValidStates = new[]
        {
            "AL", "AK", "AZ", "AR", "CA", "CO", "CT", "DE", "FL", "GA",
            "HI", "ID", "IL", "IN", "IA", "KS", "KY", "LA", "ME", "MD",
            "MA", "MI", "MN", "MS", "MO", "MT", "NE", "NV", "NH", "NJ",
            "NM", "NY", "NC", "ND", "OH", "OK", "OR", "PA", "RI", "SC",
            "SD", "TN", "TX", "UT", "VT", "VA", "WA", "WV", "WI", "WY"
        };

        private static readonly string[] ValidStatuses = new[]
        {
            "Open", "Closed", "Pending", "In Review", "Settled", "Denied"
        };

        private static readonly string[] ValidLOBs = new[]
        {
            "Auto", "Property", "Liability", "Workers Comp", "WC", "General Liability"
        };

        public (string fieldName, double confidence) ClassifyField(string value)
        {
            value = value?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(value)) return ("unknown", 0.0);

            var classifications = new List<(string field, double confidence)>
            {
                ClassifyAsClaimNumber(value),
                ClassifyAsPolicyNumber(value),
                ClassifyAsDate(value),
                ClassifyAsAmount(value),
                ClassifyAsState(value),
                ClassifyAsStatus(value),
                ClassifyAsLOB(value),
                ClassifyAsName(value)
            };

            return classifications.OrderByDescending(c => c.confidence).First();
        }

        private (string, double) ClassifyAsClaimNumber(string value)
        {
            // Exclude policy numbers first
            if (Regex.IsMatch(value, @"^POL[-0-9]+$", RegexOptions.IgnoreCase))
                return ("claim_number", 0.0);

            if (Regex.IsMatch(value, @"^CLM[-0-9]+$", RegexOptions.IgnoreCase))
                return ("claim_number", 0.99);

            if (Regex.IsMatch(value, @"^C\d{4,}$", RegexOptions.IgnoreCase))
                return ("claim_number", 0.85);

            if (value.ToUpper().StartsWith("CLM") || value.ToUpper().StartsWith("CLAIM"))
                return ("claim_number", 0.80);

            return ("claim_number", 0.0);
        }

        private (string, double) ClassifyAsPolicyNumber(string value)
        {
            if (Regex.IsMatch(value, @"^POL[-0-9]+$", RegexOptions.IgnoreCase))
                return ("policy_number", 0.98);

            if (Regex.IsMatch(value, @"^P\d{4,}$", RegexOptions.IgnoreCase))
                return ("policy_number", 0.85);

            if (value.ToUpper().StartsWith("POL") || value.ToUpper().StartsWith("POLICY"))
                return ("policy_number", 0.80);

            return ("policy_number", 0.0);
        }

        private (string, double) ClassifyAsDate(string value)
        {
            var dateFormats = new[]
            {
                "yyyy-MM-dd", "MM/dd/yyyy", "M/d/yyyy", "MM-dd-yyyy",
                "dd/MM/yyyy", "dd-MM-yyyy", "yyyy/MM/dd"
            };

            if (DateTime.TryParseExact(value, dateFormats, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out _))
                return ("loss_date", 0.99);

            if (DateTime.TryParse(value, out _))
                return ("loss_date", 0.95);

            return ("loss_date", 0.0);
        }

        private (string, double) ClassifyAsAmount(string value)
        {
            var cleanValue = value.Replace("$", "").Replace(",", "").Trim();

            if (decimal.TryParse(cleanValue, out var amount) && amount > 0)
            {
                if (value.Contains("$"))
                    return ("claim_amount", 0.98);
                if (value.Contains(".") || value.Contains(","))
                    return ("claim_amount", 0.96);
                if (amount >= 100 && amount <= 10000000)
                    return ("claim_amount", 0.90);
            }

            return ("claim_amount", 0.0);
        }

        private (string, double) ClassifyAsState(string value)
        {
            if (ValidStates.Contains(value.ToUpper()))
                return ("state", 0.99);

            return ("state", 0.0);
        }

        private (string, double) ClassifyAsStatus(string value)
        {
            var match = ValidStatuses.FirstOrDefault(s =>
                s.Equals(value, StringComparison.OrdinalIgnoreCase));

            if (match != null)
                return ("status", 0.98);

            return ("status", 0.0);
        }

        private (string, double) ClassifyAsLOB(string value)
        {
            var match = ValidLOBs.FirstOrDefault(lob =>
                lob.Equals(value, StringComparison.OrdinalIgnoreCase));

            if (match != null)
                return ("status", 0.97);

            if (value.ToLower().Contains("auto") || value.ToLower().Contains("vehicle"))
                return ("line_of_business", 0.85);
            if (value.ToLower().Contains("property") || value.ToLower().Contains("home"))
                return ("line_of_business", 0.85);
            if (value.ToLower().Contains("liability"))
                return ("line_of_business", 0.85);
            if (value.ToLower().Contains("work") || value.ToLower().Contains("comp"))
                return ("line_of_business", 0.85);

            return ("line_of_business", 0.0);
        }

        private (string, double) ClassifyAsName(string value)
        {
            if (value.Split(' ').Length >= 2 &&
                !value.Any(char.IsDigit) &&
                value.Length > 5)
                return ("claimant_name", 0.75);

            return ("claimant_name", 0.0);
        }
    }
}
