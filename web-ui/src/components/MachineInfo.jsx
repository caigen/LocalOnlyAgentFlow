import { useState, useEffect } from 'react';
import { api } from '../services/api';
import './MachineInfo.css';

function MachineInfo() {
  const [capabilities, setCapabilities] = useState(null);
  const [compatibility, setCompatibility] = useState([]);
  const [models, setModels] = useState([]);
  const [loading, setLoading] = useState(true);
  const [selectedTags, setSelectedTags] = useState([]);
  const [sortBy, setSortBy] = useState('name'); // 'name', 'size', 'ram', 'performance', 'status'
  const [sortDirection, setSortDirection] = useState('asc'); // 'asc' or 'desc'

  useEffect(() => {
    loadMachineInfo();
  }, []);

  const loadMachineInfo = async () => {
    try {
      const [caps, compat, modelData] = await Promise.all([
        api.getMachineCapabilities(),
        api.getAllModelsCompatibility(),
        api.getModels()
      ]);
      setCapabilities(caps);
      setCompatibility(compat);
      setModels(modelData);
    } catch (err) {
      console.error('Failed to load machine info:', err);
    } finally {
      setLoading(false);
    }
  };

  const getPerformanceBadge = (performance) => {
    const badges = {
      'Fast': { class: 'perf-fast', icon: '⚡', label: 'Fast' },
      'Medium': { class: 'perf-medium', icon: '✓', label: 'Good' },
      'Medium-Slow': { class: 'perf-slow', icon: '⚠', label: 'Moderate' },
      'Slow': { class: 'perf-very-slow', icon: '🐌', label: 'Slow' }
    };
    return badges[performance] || { class: 'perf-unknown', icon: '?', label: 'Unknown' };
  };

  const formatModelSize = (sizeBytes) => {
    const sizeMB = sizeBytes / (1024 * 1024);
    if (sizeMB < 1000) {
      return `~${Math.round(sizeMB)}MB`;
    }
    const sizeGB = sizeBytes / (1024 * 1024 * 1024);
    return `~${sizeGB.toFixed(1)}GB`;
  };

  const getPerformanceOrder = (performance) => {
    const order = { 'Fast': 4, 'Medium': 3, 'Medium-Slow': 2, 'Slow': 1 };
    return order[performance] || 0;
  };

  const handleSort = (column) => {
    if (sortBy === column) {
      setSortDirection(sortDirection === 'asc' ? 'desc' : 'asc');
    } else {
      setSortBy(column);
      setSortDirection('asc');
    }
  };

  const getModelTags = (modelId) => {
    const model = models.find(m => m.id === modelId);
    return model?.tags || [];
  };

  const getAllAvailableTags = () => {
    const tagsSet = new Set();
    models.forEach(m => {
      if (m.tags) {
        m.tags.forEach(tag => tagsSet.add(tag));
      }
    });
    return Array.from(tagsSet).sort();
  };

  const toggleTag = (tag) => {
    setSelectedTags(prev =>
      prev.includes(tag)
        ? prev.filter(t => t !== tag)
        : [...prev, tag]
    );
  };

  const getFilteredCompatibility = () => {
    if (selectedTags.length === 0) return compatibility;
    return compatibility.filter(c => {
      const modelTags = getModelTags(c.modelId);
      return selectedTags.every(tag => modelTags.includes(tag));
    });
  };

  const getSortedCompatibility = (models) => {
    return [...models].sort((a, b) => {
      let compareA, compareB;

      switch (sortBy) {
        case 'name':
          compareA = a.modelName.toLowerCase();
          compareB = b.modelName.toLowerCase();
          break;
        case 'size':
          compareA = a.sizeBytes || 0;
          compareB = b.sizeBytes || 0;
          break;
        case 'ram':
          compareA = a.minRamGB || 0;
          compareB = b.minRamGB || 0;
          break;
        case 'performance':
          compareA = getPerformanceOrder(a.expectedPerformance);
          compareB = getPerformanceOrder(b.expectedPerformance);
          break;
        case 'status':
          compareA = a.canRun ? 1 : 0;
          compareB = b.canRun ? 1 : 0;
          break;
        default:
          return 0;
      }

      if (compareA < compareB) return sortDirection === 'asc' ? -1 : 1;
      if (compareA > compareB) return sortDirection === 'asc' ? 1 : -1;
      return 0;
    });
  };

  const filteredCompat = getSortedCompatibility(getFilteredCompatibility());
  const compatibleCount = compatibility.filter(c => c.canRun).length;
  const totalCount = compatibility.length;

  if (loading) {
    return (
      <div className="machine-info-page">
        <div className="loading">Loading machine information...</div>
      </div>
    );
  }

  return (
    <div className="machine-info-page">
      <div className="page-header">
        <h1>💻 Machine Information</h1>
        <p className="page-description">
          View your system hardware capabilities and model compatibility
        </p>
      </div>

      {capabilities && (
        <div className="hardware-section">
          <h2>Hardware Specifications</h2>
          <div className="hardware-grid">
            <div className="hardware-card">
              <div className="hardware-icon">🧠</div>
              <div className="hardware-details">
                <div className="hardware-label">CPU</div>
                <div className="hardware-value">{capabilities.cpuName}</div>
                <div className="hardware-meta">{capabilities.cpuCores} cores • {capabilities.logicalProcessors} threads</div>
              </div>
            </div>

            <div className="hardware-card">
              <div className="hardware-icon">💾</div>
              <div className="hardware-details">
                <div className="hardware-label">RAM</div>
                <div className="hardware-value">{capabilities.totalRamGB} GB</div>
                <div className="hardware-meta">{capabilities.availableRamGB} GB available</div>
              </div>
            </div>

            {capabilities.hasGpu && (
              <div className="hardware-card">
                <div className="hardware-icon">🎮</div>
                <div className="hardware-details">
                  <div className="hardware-label">GPU</div>
                  <div className="hardware-value">{capabilities.gpuName}</div>
                  <div className="hardware-meta">{capabilities.gpuVramGB} GB VRAM</div>
                </div>
              </div>
            )}

            <div className="hardware-card">
              <div className="hardware-icon">💻</div>
              <div className="hardware-details">
                <div className="hardware-label">Operating System</div>
                <div className="hardware-value">{capabilities.platform}</div>
                <div className="hardware-meta">{capabilities.operatingSystem}</div>
              </div>
            </div>
          </div>
        </div>
      )}

      <div className="compatibility-section">
        <div className="section-header">
          <div>
            <h2>Model Compatibility</h2>
            <p className="compatibility-summary">
              {compatibleCount} of {totalCount} models can run on your machine
            </p>
          </div>
        </div>

        {/* Inline Filters */}
        {models.length > 0 && (
          <div className="inline-filters">
            <div className="inline-tag-filters">
              <span className="filter-label">Filter by tags:</span>
              {getAllAvailableTags().map(tag => (
                <button
                  key={tag}
                  className={`inline-tag-button ${selectedTags.includes(tag) ? 'selected' : ''}`}
                  onClick={() => toggleTag(tag)}
                >
                  {tag}
                </button>
              ))}
              {selectedTags.length > 0 && (
                <button
                  className="clear-filters-button"
                  onClick={() => setSelectedTags([])}
                >
                  ✕ Clear
                </button>
              )}
            </div>
          </div>
        )}

        <div className="compatibility-table">
          <div className="table-header">
            <div className="col-model sortable" onClick={() => handleSort('name')}>
              Model {sortBy === 'name' && (sortDirection === 'asc' ? '↑' : '↓')}
            </div>
            <div className="col-size sortable" onClick={() => handleSort('size')}>
              Size {sortBy === 'size' && (sortDirection === 'asc' ? '↑' : '↓')}
            </div>
            <div className="col-ram sortable" onClick={() => handleSort('ram')}>
              RAM Required {sortBy === 'ram' && (sortDirection === 'asc' ? '↑' : '↓')}
            </div>
            <div className="col-execution">Execution</div>
            <div className="col-performance sortable" onClick={() => handleSort('performance')}>
              Performance {sortBy === 'performance' && (sortDirection === 'asc' ? '↑' : '↓')}
            </div>
            <div className="col-status sortable" onClick={() => handleSort('status')}>
              Status {sortBy === 'status' && (sortDirection === 'asc' ? '↑' : '↓')}
            </div>
          </div>

          <div className="table-body">
            {filteredCompat.map((model) => {
              const badge = getPerformanceBadge(model.expectedPerformance);
              const modelTags = getModelTags(model.modelId);
              return (
                <div key={model.modelId} className={`table-row ${!model.canRun ? 'incompatible' : ''}`}>
                  <div className="col-model">
                    <div className="model-name">{model.modelName}</div>
                    <div className="model-tags">
                      {modelTags.map(tag => (
                        <span key={tag} className="model-tag">{tag}</span>
                      ))}
                    </div>
                  </div>
                  <div className="col-size">{formatModelSize(model.sizeBytes)}</div>
                  <div className="col-ram">{model.minRamGB}GB</div>
                  <div className="col-execution">
                    <span className={`exec-badge exec-${model.recommendedExecution.toLowerCase()}`}>
                      {model.recommendedExecution}
                    </span>
                  </div>
                  <div className="col-performance">
                    {model.canRun && (
                      <span className={`perf-badge ${badge.class}`}>
                        {badge.icon} {badge.label}
                      </span>
                    )}
                  </div>
                  <div className="col-status">
                    {model.canRun ? (
                      <span className="status-badge status-ok">✓ Compatible</span>
                    ) : (
                      <span className="status-badge status-no">✗ Not Compatible</span>
                    )}
                  </div>
                </div>
              );
            })}
          </div>
        </div>

        {filteredCompat.length === 0 && (
          <div className="no-models">No models found for the selected filter</div>
        )}
      </div>
    </div>
  );
}

export default MachineInfo;
