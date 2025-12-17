using AutoMappingEngine.Models;
using Azure.AI.OpenAI;
using Azure;
using System.Text.Json;

namespace AutoMappingEngine.Services
{
    public class ClaimParserAsync
    {
        private readonly FieldClassifier _classifier;
        private readonly RulesEngine _rulesEngine;
        private readonly string? _apiKey;
        private readonly string? _deploymentName;
        private readonly bool _enableLLM;

        public ClaimParserAsync(IConfiguration configuration)
        {
            _classifier = new FieldClassifier();
            _rulesEngine = new RulesEngine();
            _apiKey = configuration["OpenAI:ApiKey"];
            _deploymentName = configuration["OpenAI:DeploymentName"];
            _enableLLM = configuration.GetValue<bool>("OpenAI:EnableLLM");
        }

        public async Task<List<MappedClaim>> ProcessFileAsync(string content, bool useLLM = false)
        {
            var lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var tasks = lines.Select(line => ProcessLineAsync(line, useLLM && _enableLLM));
            return (await Task.WhenAll(tasks)).ToList();
        }

        private async Task<MappedClaim> ProcessLineAsync(string line, bool useLLM)
        {
            var result = new MappedClaim { OriginalLine = line };

            // Stage 1: Pattern-based classification
            var delimiters = new[] { '|', ',', '\t', ';' };
            var fields = line.Split(delimiters, StringSplitOptions.None)
                            .Select(f => f.Trim())
                            .Where(f => !string.IsNullOrWhiteSpace(f))
                            .ToList();

            var mappedFields = new ClaimRecord();
            var confidenceScores = new Dictionary<string, double>();

            foreach (var field in fields)
            {
                var (fieldName, confidence) = _classifier.ClassifyField(field);

                if (confidence > (confidenceScores.GetValueOrDefault(fieldName, 0)))
                {
                    var property = typeof(ClaimRecord).GetProperty(fieldName);
                    if (property != null)
                    {
                        property.SetValue(mappedFields, field);
                        confidenceScores[fieldName] = confidence;
                    }
                }
            }

            result.MappedFields = mappedFields;
            result.FieldConfidence = confidenceScores;

            // Calculate confidence based on critical fields (minimum approach)
            var criticalFields = new[] { "claim_number", "loss_date", "claim_amount", "state", "status", "line_of_business" };
            var criticalConfidences = criticalFields
                .Select(f => confidenceScores.GetValueOrDefault(f, 0.0))
                .ToList();

            result.OverallConfidence = criticalConfidences.Any() ? criticalConfidences.Min() : 0.0;

            // Stage 2: LLM fallback for low-confidence records
            if (useLLM && result.OverallConfidence < 0.95)
            {
                try
                {
                    var llmResult = await ParseWithLLMAsync(line);
                    if (llmResult != null)
                    {
                        // Re-map with LLM results
                        result.MappedFields = llmResult;
                        result.UsedLLM = true;

                        // Recalculate confidence with LLM results
                        var newConfidence = new Dictionary<string, double>();
                        foreach (var prop in typeof(ClaimRecord).GetProperties())
                        {
                            var value = prop.GetValue(llmResult)?.ToString();
                            if (!string.IsNullOrWhiteSpace(value))
                            {
                                newConfidence[prop.Name] = 0.90; // LLM gives good confidence
                            }
                        }
                        result.FieldConfidence = newConfidence;
                        result.OverallConfidence = newConfidence.Values.Any() ? newConfidence.Values.Min() : 0.0;
                    }
                }
                catch
                {
                    // LLM failed, keep pattern-based results
                }
            }

            // Validation and action determination
            result.ValidationErrors = _rulesEngine.ValidateClaim(result.MappedFields);
            result.Action = _rulesEngine.DetermineAction(result.OverallConfidence, result.ValidationErrors.Any());

            return result;
        }

        private async Task<ClaimRecord?> ParseWithLLMAsync(string line)
        {
            if (string.IsNullOrWhiteSpace(_apiKey) || string.IsNullOrWhiteSpace(_deploymentName))
                return null;

            try
            {
                var client = new OpenAIClient(new Uri("https://api.openai.com/v1"), new AzureKeyCredential(_apiKey));

                var prompt = $@"Parse this claim data into JSON with these exact fields:
claim_number, policy_number, loss_date (YYYY-MM-DD), claim_amount (number only), state (2-letter code), 
status (Open/Closed/Pending), line_of_business, claimant_name.

Data: {line}

Return only valid JSON, no explanations.";

                var chatCompletionsOptions = new ChatCompletionsOptions
                {
                    DeploymentName = _deploymentName,
                    Messages =
                    {
                        new ChatRequestSystemMessage("You are a claims data parser. Return only valid JSON."),
                        new ChatRequestUserMessage(prompt)
                    },
                    Temperature = 0.0f,
                    MaxTokens = 500
                };

                var response = await client.GetChatCompletionsAsync(chatCompletionsOptions);
                var content = response.Value.Choices[0].Message.Content;

                // Extract JSON from response
                var jsonStart = content.IndexOf('{');
                var jsonEnd = content.LastIndexOf('}');
                if (jsonStart >= 0 && jsonEnd > jsonStart)
                {
                    var json = content.Substring(jsonStart, jsonEnd - jsonStart + 1);
                    return JsonSerializer.Deserialize<ClaimRecord>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
            }
            catch
            {
                // Fail silently, return null
            }

            return null;
        }
    }
}
