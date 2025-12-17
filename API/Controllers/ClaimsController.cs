using AutoMappingEngine.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoMappingEngine.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClaimsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ClaimsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("process-sample")]
        public async Task<IActionResult> ProcessSample([FromBody] ProcessRequest request)
        {
            var parser = new ClaimParserAsync(_configuration);
            var sampleData = GetSampleData();
            var results = await parser.ProcessFileAsync(sampleData, request.UseLLM);
            return Ok(results);
        }

        [HttpGet("sample-data")]
        public IActionResult GetSampleDataEndpoint()
        {
            return Ok(new { data = GetSampleData() });
        }

        [HttpGet("config")]
        public IActionResult GetConfig()
        {
            var apiKey = _configuration["OpenAI:ApiKey"];
            var isConfigured = !string.IsNullOrWhiteSpace(apiKey) && apiKey != "your-api-key-here";
            return Ok(new { isLLMConfigured = isConfigured });
        }

        private string GetSampleData()
        {
            return @"CLM-2024-001|2024-01-15|25000.00|TX|Open|Auto|POL-123456|John Smith
CLM-2024-002|2024-02-20|15000.50|CA|Closed|Property|POL-789012|Jane Doe
CLM-2024-003|2024-03-10|30000.75|NY|Pending|Liability|POL-345678|Bob Johnson
CLM-2024-004|2024-04-05|12000|FL|Open|Auto|POL-901234|Alice Williams
2024-05-12,CLM-2024-005,18000,IL,WC,Closed,POL-567890,Charlie Brown
CLM-2024-006,2024-06-18,$22,000,WA,Open,Property,POL-234567,Diana Prince
Open|MA|Auto|28000.50|2024-07-22|CLM-2024-007|POL-890123|Eve Adams
CLM-2024-008	2024-08-30	16000.75	OH	Closed	Liability	POL-456789	Frank Miller
CLM-2024-009;2024-09-14;19000;PA;Open;Workers Comp;POL-012345;Grace Lee
CLM-2024-010,2024-10-08,21000.25,GA,Pending,Property,POL-678901,Henry Wilson
CLM-2024-011|January 5th 2024|fifteen thousand|Texas|being reviewed|car crash|POL-555-ABCD|Michael Chen
CLM9|11/30/24|350|TX|Pending|Auto|P9|Test";
        }
    }

    public class ProcessRequest
    {
        public bool UseLLM { get; set; }
    }
}
