const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5086';

async function request(path, options = {}) {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    headers: { 'Content-Type': 'application/json', ...(options.headers ?? {}) },
    ...options
  });

  if (!response.ok) {
    const error = await response.text();
    throw new Error(error || `Request failed: ${response.status}`);
  }

  if (response.status === 204) return null;
  return response.json();
}

export const api = {
  getVendors: () => request('/api/vendors'),
  getVendor: (vendorId) => request(`/api/vendors/${vendorId}`),
  createVendor: (vendor) => request('/api/vendors', { method: 'POST', body: JSON.stringify(vendor) }),
  createFinding: (vendorId, finding) => request(`/api/vendors/${vendorId}/findings`, { method: 'POST', body: JSON.stringify(finding) }),
  getAiSummary: (vendorId) => request(`/api/vendors/${vendorId}/ai-summary`, { method: 'POST' })
};
