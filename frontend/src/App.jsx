import { useEffect, useMemo, useState } from 'react';
import { api } from './api.js';

const today = new Date().toISOString().slice(0, 10);

const emptyVendor = { name: '', category: '', owner: '' };
const emptyFinding = { severity: 'Medium', status: 'Open', notes: '', findingDate: today };

export default function App() {
  const [vendors, setVendors] = useState([]);
  const [selectedVendorId, setSelectedVendorId] = useState(null);
  const [selectedVendor, setSelectedVendor] = useState(null);
  const [vendorForm, setVendorForm] = useState(emptyVendor);
  const [findingForm, setFindingForm] = useState(emptyFinding);
  const [aiSummary, setAiSummary] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  useEffect(() => {
    loadVendors();
  }, []);

  useEffect(() => {
    if (selectedVendorId) {
      loadVendor(selectedVendorId);
      setAiSummary(null);
    }
  }, [selectedVendorId]);

  const selectedVendorName = useMemo(() => selectedVendor?.name ?? 'Select a vendor', [selectedVendor]);

  async function loadVendors() {
    setError('');
    try {
      const data = await api.getVendors();
      setVendors(data);
      if (!selectedVendorId && data.length > 0) setSelectedVendorId(data[0].id);
    } catch (err) {
      setError(err.message);
    }
  }

  async function loadVendor(vendorId) {
    setError('');
    try {
      const data = await api.getVendor(vendorId);
      setSelectedVendor(data);
    } catch (err) {
      setError(err.message);
    }
  }

  async function handleCreateVendor(event) {
    event.preventDefault();
    setError('');
    try {
      const created = await api.createVendor(vendorForm);
      setVendorForm(emptyVendor);
      await loadVendors();
      setSelectedVendorId(created.id);
    } catch (err) {
      setError(err.message);
    }
  }

  async function handleCreateFinding(event) {
    event.preventDefault();
    if (!selectedVendorId) return;
    setError('');
    try {
      await api.createFinding(selectedVendorId, findingForm);
      setFindingForm(emptyFinding);
      await loadVendor(selectedVendorId);
      await loadVendors();
      setAiSummary(null);
    } catch (err) {
      setError(err.message);
    }
  }

  async function handleGenerateSummary() {
    if (!selectedVendorId) return;
    setLoading(true);
    setError('');
    try {
      const result = await api.getAiSummary(selectedVendorId);
      setAiSummary(result);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }

  return (
    <main className="page">
      <header className="hero">
        <div>
          <p className="eyebrow">AI-powered Vendor Audit Management</p>
          <h1>Vendor Audit Risk Assistant</h1>
          <p>Track vendors, record audit findings, and generate an explainable Low / Medium / High risk summary.</p>
        </div>
      </header>

      {error && <div className="error">{error}</div>}

      <section className="layout">
        <aside className="panel vendors-panel">
          <div className="panel-header">
            <h2>Vendors</h2>
            <span>{vendors.length} seeded/created</span>
          </div>

          <div className="vendor-list">
            {vendors.map(vendor => (
              <button
                key={vendor.id}
                className={`vendor-card ${vendor.id === selectedVendorId ? 'active' : ''}`}
                onClick={() => setSelectedVendorId(vendor.id)}
              >
                <strong>{vendor.name}</strong>
                <span>{vendor.category}</span>
                <small>{vendor.findingCount} findings • {vendor.openFindingCount} unresolved</small>
              </button>
            ))}
          </div>

          <form className="mini-form" onSubmit={handleCreateVendor}>
            <h3>Add vendor</h3>
            <input placeholder="Vendor name" value={vendorForm.name} onChange={e => setVendorForm({ ...vendorForm, name: e.target.value })} required />
            <input placeholder="Category" value={vendorForm.category} onChange={e => setVendorForm({ ...vendorForm, category: e.target.value })} />
            <input placeholder="Owner" value={vendorForm.owner} onChange={e => setVendorForm({ ...vendorForm, owner: e.target.value })} />
            <button type="submit">Add Vendor</button>
          </form>
        </aside>

        <section className="panel details-panel">
          <div className="panel-header">
            <div>
              <h2>{selectedVendorName}</h2>
              {selectedVendor && <span>{selectedVendor.category} • Owner: {selectedVendor.owner || 'Not assigned'}</span>}
            </div>
            <button className="primary" onClick={handleGenerateSummary} disabled={!selectedVendorId || loading}>
              {loading ? 'Generating...' : 'Generate AI Summary'}
            </button>
          </div>

          {aiSummary && (
            <article className={`summary-card risk-${aiSummary.suggestedRiskRating.toLowerCase()}`}>
              <div className="risk-row">
                <h3>Suggested Risk: {aiSummary.suggestedRiskRating}</h3>
                <span>{aiSummary.vendorName}</span>
              </div>
              <p>{aiSummary.summary}</p>
              <p><strong>Reasoning:</strong> {aiSummary.reasoning}</p>
              <div className="summary-grid">
                <div>
                  <h4>Key findings</h4>
                  <ul>{aiSummary.keyFindings.map(item => <li key={item}>{item}</li>)}</ul>
                </div>
                <div>
                  <h4>Recommended actions</h4>
                  <ul>{aiSummary.recommendedActions.map(item => <li key={item}>{item}</li>)}</ul>
                </div>
              </div>
            </article>
          )}

          <div className="findings-header">
            <h3>Audit Findings</h3>
            <span>{selectedVendor?.findings?.length ?? 0} total</span>
          </div>

          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Date</th>
                  <th>Severity</th>
                  <th>Status</th>
                  <th>Notes</th>
                </tr>
              </thead>
              <tbody>
                {selectedVendor?.findings?.map(finding => (
                  <tr key={finding.id}>
                    <td>{finding.findingDate}</td>
                    <td><span className={`pill severity-${finding.severity.toLowerCase()}`}>{finding.severity}</span></td>
                    <td>{finding.status}</td>
                    <td>{finding.notes}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          {selectedVendor && (
            <form className="finding-form" onSubmit={handleCreateFinding}>
              <h3>Add finding</h3>
              <div className="form-grid">
                <select value={findingForm.severity} onChange={e => setFindingForm({ ...findingForm, severity: e.target.value })}>
                  <option>Low</option>
                  <option>Medium</option>
                  <option>High</option>
                  <option>Critical</option>
                </select>
                <select value={findingForm.status} onChange={e => setFindingForm({ ...findingForm, status: e.target.value })}>
                  <option>Open</option>
                  <option>InProgress</option>
                  <option>Closed</option>
                </select>
                <input type="date" value={findingForm.findingDate} onChange={e => setFindingForm({ ...findingForm, findingDate: e.target.value })} />
              </div>
              <textarea placeholder="Finding notes" value={findingForm.notes} onChange={e => setFindingForm({ ...findingForm, notes: e.target.value })} required />
              <button type="submit">Add Finding</button>
            </form>
          )}
        </section>
      </section>
    </main>
  );
}
