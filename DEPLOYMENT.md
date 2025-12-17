# Azure Deployment Guide

## Deploy to Azure

### 1. Create Azure Resources

```bash
# Login to Azure
az login

# Create API App Service
az webapp create --resource-group chatbot-rg --plan your-app-service-plan --name auto-mapping-api --runtime "DOTNET|8.0"

# Create Static Web App for frontend
az staticwebapp create --name auto-mapping-ui --resource-group chatbot-rg --location "eastus" --source https://github.com/velagalasr/auto-mapping-engine --branch main --app-location "UI-Web" --output-location ".next"
```

### 2. Configure API Settings

```bash
# Set OpenAI API key
az webapp config appsettings set --resource-group chatbot-rg --name auto-mapping-api --settings OpenAI__ApiKey="your-api-key" OpenAI__DeploymentName="gpt-4" OpenAI__EnableLLM="true"

# Enable CORS
az webapp cors add --resource-group chatbot-rg --name auto-mapping-api --allowed-origins "*"
```

### 3. Deploy API

```bash
cd API
dotnet publish -c Release -o ./publish
az webapp deployment source config-zip --resource-group chatbot-rg --name auto-mapping-api --src ./publish.zip
```

### 4. Update Frontend API URL

Edit `UI-Web/app/page.tsx`:

```typescript
const API_BASE_URL = 'https://auto-mapping-api.azurewebsites.net';
```

### 5. Deploy Frontend

GitHub Actions will automatically deploy when you push to main branch.

## Environment Variables

### API (Azure App Service Settings)
- `OpenAI__ApiKey`: Your OpenAI API key
- `OpenAI__DeploymentName`: GPT-4 model name
- `OpenAI__EnableLLM`: true

### Frontend (Build-time)
- `NEXT_PUBLIC_API_URL`: API base URL

## Monitoring

- **API Logs**: Azure Portal > App Service > Log stream
- **Frontend Logs**: Azure Portal > Static Web App > Application Insights
- **Costs**: OpenAI usage dashboard

## Scaling

- **API**: Azure App Service plan (B1 or higher)
- **Frontend**: Azure Static Web Apps (Free tier supports 100GB bandwidth/month)
