import type { AnalysisResult } from '../types';

const API_BASE = 'http://localhost:5241';

export async function analyzeDirectory(directoryPath: string): Promise<AnalysisResult> {
  const res = await fetch(`${API_BASE}/api/analysis`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ directoryPath }),
  });

  if (!res.ok) {
    const text = await res.text();
    throw new Error(text || `Request failed with status ${res.status}`);
  }

  return res.json() as Promise<AnalysisResult>;
}
