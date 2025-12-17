'use client';

import { useState, useEffect } from 'react';
import axios from 'axios';
import { CheckCircle, AlertCircle, AlertTriangle, XCircle } from 'lucide-react';

const API_BASE_URL = 'http://localhost:5000';

const SAMPLE_DATA = `CLM-2024-001|2024-01-15|25000.00|TX|Open|Auto|POL-123456|John Smith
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
CLM9|11/30/24|350|TX|Pending|Auto|P9|Test`;

export default function Home() {
  const [results, setResults] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const [useLLM, setUseLLM] = useState(false);
  const [isLLMConfigured, setIsLLMConfigured] = useState(false);

  useEffect(() => {
    checkLLMConfig();
  }, []);

  const checkLLMConfig = async () => {
    try {
      const response = await axios.get(`${API_BASE_URL}/api/claims/config`);
      setIsLLMConfigured(response.data.isLLMConfigured);
    } catch (error) {
      console.error('Error checking LLM config:', error);
    }
  };

  const processSample = async () => {
    setLoading(true);
    try {
      const response = await axios.post(`${API_BASE_URL}/api/claims/process-sample`, {
        useLLM: useLLM
      });
      setResults(response.data);
    } catch (error) {
      console.error('Error processing sample:', error);
      alert('Error processing data. Make sure the API is running on port 5000.');
    } finally {
      setLoading(false);
    }
  };

  const getActionColor = (action: string) => {
    switch (action) {
      case 'Auto-Insert': return 'bg-green-100 text-green-800';
      case 'Insert + Audit': return 'bg-yellow-100 text-yellow-800';
      case 'Manual Review': return 'bg-orange-100 text-orange-800';
      case 'Validation Failed': return 'bg-red-100 text-red-800';
      default: return 'bg-gray-100 text-gray-800';
    }
  };

  const getActionIcon = (action: string) => {
    switch (action) {
      case 'Auto-Insert': return <CheckCircle className="w-4 h-4" />;
      case 'Insert + Audit': return <AlertTriangle className="w-4 h-4" />;
      case 'Manual Review': return <AlertCircle className="w-4 h-4" />;
      case 'Validation Failed': return <XCircle className="w-4 h-4" />;
      default: return null;
    }
  };

  return (
    <div className="min-h-screen p-8 bg-gray-50">
      <div className="max-w-7xl mx-auto">
        <h1 className="text-4xl font-bold mb-8 text-gray-800">Auto Mapping Engine</h1>

        <div className="bg-white rounded-lg shadow-md p-6 mb-6">
          <h2 className="text-2xl font-semibold mb-4">Sample Data</h2>
          <pre className="bg-gray-100 p-4 rounded overflow-x-auto text-sm">
            {SAMPLE_DATA}
          </pre>
        </div>

        <div className="bg-white rounded-lg shadow-md p-6 mb-6">
          <h2 className="text-2xl font-semibold mb-4">AI Configuration</h2>
          <label className="flex items-center space-x-2">
            <input
              type="checkbox"
              checked={useLLM}
              onChange={(e) => setUseLLM(e.target.checked)}
              disabled={!isLLMConfigured}
              className="w-4 h-4"
            />
            <span>Use OpenAI for low-confidence records (&lt; 95%)</span>
            {!isLLMConfigured && (
              <span className="text-sm text-red-600">(Configure API key in appsettings.json)</span>
            )}
          </label>
        </div>

        <button
          onClick={processSample}
          disabled={loading}
          className="bg-blue-600 text-white px-6 py-3 rounded-lg hover:bg-blue-700 disabled:bg-gray-400 disabled:cursor-not-allowed font-semibold shadow-md"
        >
          {loading ? 'Processing...' : 'Process Sample Data'}
        </button>

        {results.length > 0 && (
          <div className="mt-8 bg-white rounded-lg shadow-md overflow-hidden">
            <div className="overflow-x-auto">
              <table className="min-w-full divide-y divide-gray-200">
                <thead className="bg-gray-50">
                  <tr>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">Action</th>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">Confidence</th>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">Claim #</th>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">Loss Date</th>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">Amount</th>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">State</th>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">Status</th>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">LOB</th>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">LLM</th>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">Errors</th>
                  </tr>
                </thead>
                <tbody className="bg-white divide-y divide-gray-200">
                  {results.map((result, index) => (
                    <tr key={index} className={getActionColor(result.Action).replace('text', 'bg').replace('800', '50')}>
                      <td className="px-4 py-3 whitespace-nowrap">
                        <span className={`inline-flex items-center gap-1 px-2 py-1 rounded-full text-xs font-medium ${getActionColor(result.Action)}`}>
                          {getActionIcon(result.Action)}
                          {result.Action}
                        </span>
                      </td>
                      <td className="px-4 py-3 whitespace-nowrap text-sm">
                        {(result.OverallConfidence * 100).toFixed(0)}%
                      </td>
                      <td className="px-4 py-3 whitespace-nowrap text-sm">{result.MappedFields.claim_number || 'N/A'}</td>
                      <td className="px-4 py-3 whitespace-nowrap text-sm">{result.MappedFields.loss_date || 'N/A'}</td>
                      <td className="px-4 py-3 whitespace-nowrap text-sm">{result.MappedFields.claim_amount || 'N/A'}</td>
                      <td className="px-4 py-3 whitespace-nowrap text-sm">{result.MappedFields.state || 'N/A'}</td>
                      <td className="px-4 py-3 whitespace-nowrap text-sm">{result.MappedFields.status || 'N/A'}</td>
                      <td className="px-4 py-3 whitespace-nowrap text-sm">{result.MappedFields.line_of_business || 'N/A'}</td>
                      <td className="px-4 py-3 whitespace-nowrap text-sm">{result.UsedLLM ? '✓' : ''}</td>
                      <td className="px-4 py-3 text-sm">
                        {result.ValidationErrors.length > 0 && (
                          <ul className="text-red-600 text-xs list-disc list-inside">
                            {result.ValidationErrors.map((err: string, i: number) => (
                              <li key={i}>{err}</li>
                            ))}
                          </ul>
                        )}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}
