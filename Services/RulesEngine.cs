using AutoMappingEngine.Models;
using System.Text.RegularExpressions;

namespace AutoMappingEngine.Services
{
    public class RulesEngine
    {
        public List<string> ValidateClaim(ClaimRecord claim)
        {
            var errors = new List<string>();

            // Claim number validation
            if (string.IsNullOrWhiteSpace(claim.claim_number))
                errors.Add("Claim number is required");
            else if (!Regex.IsMatch(claim.claim_number, @"^CLM[-0-9]+$", RegexOptions.IgnoreCase))
                errors.Add("Claim number must be in format CLM-YYYY-### or CLM###");

            // Loss date validation
            if (string.IsNullOrWhiteSpace(claim.loss_date))
                errors.Add("Loss date is required");
            else if (DateTime.TryParse(claim.loss_date, out var lossDate))
            {
                if (lossDate > DateTime.Now)
                    errors.Add("Loss date cannot be in the future");
                if (lossDate < DateTime.Now.AddYears(-10))
                    errors.Add("Loss date cannot be more than 10 years ago");
            }
            else
                errors.Add("Loss date is not a valid date");

            // Claim amount validation
            if (string.IsNullOrWhiteSpace(claim.claim_amount))
                errors.Add("Claim amount is required");
            else
            {
                var cleanAmount = claim.claim_amount.Replace("$", "").Replace(",", "").Trim();
                if (decimal.TryParse(cleanAmount, out var amount))
                {
                    if (amount <= 0)
                        errors.Add("Claim amount must be greater than 0");
                    if (amount > 10000000)
                        errors.Add("Claim amount exceeds maximum allowed ($10,000,000)");
                }
                else
                    errors.Add("Claim amount is not a valid number");
            }

            // State validation
            if (string.IsNullOrWhiteSpace(claim.state))
                errors.Add("State is required");
            else if (claim.state.Length != 2)
                errors.Add("State must be a 2-letter code");

            // Status validation
            if (string.IsNullOrWhiteSpace(claim.status))
                errors.Add("Status is required");

            // Line of business validation
            if (string.IsNullOrWhiteSpace(claim.line_of_business))
                errors.Add("Line of business is required");

            return errors;
        }

        public string DetermineAction(double confidence, bool hasValidationErrors)
        {
            if (hasValidationErrors)
                return "Validation Failed";

            if (confidence >= 0.95)
                return "Auto-Insert";
            else if (confidence >= 0.80)
                return "Insert + Audit";
            else
                return "Manual Review";
        }
    }
}
