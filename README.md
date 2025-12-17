# Auto Mapping Engine

AI-powered claims data mapping engine using pattern-based classification and OpenAI GPT-4 for ambiguous cases.

## Features

- **Pattern-Based Classification**: Fast, cost-free field identification using regex patterns
- **LLM Fallback**: OpenAI GPT-4 integration for low-confidence records (< 95%)
- **Confidence-Based Actions**:
  - ≥95%: Auto-Insert (green)
  - 80-95%: Insert+Audit (yellow)
  - <80%: Manual Review (orange)
  - Validation Failed: Red
- **Business Rules Validation**: Enforces claim number format, date ranges, amount limits
- **Web UI**: Next.js frontend with real-time processing

## Architecture

- **Backend**: ASP.NET Core 8.0 Web API
- **Frontend**: Next.js 14 + React + TypeScript + Tailwind CSS
- **AI**: Azure OpenAI (GPT-4) with cost-optimized two-stage processing

## Setup

### Prerequisites

- .NET 8.0 SDK
- Node.js 18+
- OpenAI API key

### API Setup

```bash
cd API
dotnet restore
dotnet build
# Add your OpenAI API key to appsettings.json
dotnet run --urls "http://localhost:5000"
```

### Frontend Setup

```bash
cd UI-Web
npm install
npm run dev
```

## Configuration

Edit `API/appsettings.json`:

```json
{
  "OpenAI": {
    "ApiKey": "your-openai-api-key",
    "DeploymentName": "gpt-4",
    "EnableLLM": true
  }
}
```

## Sample Data

The application includes 12 sample records demonstrating:
- Clean, well-formatted data (Auto-Insert)
- Various formatting challenges (Insert+Audit)
- Natural language input (LLM benefit)
- Ambiguous data (Manual Review)

## Deployment

See [DEPLOYMENT.md](DEPLOYMENT.md) for Azure deployment instructions.

## License

MIT
