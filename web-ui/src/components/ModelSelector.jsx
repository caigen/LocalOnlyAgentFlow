import { useState, useEffect } from 'react';
import { api } from '../services/api';
import './ModelSelector.css';

export default function ModelSelector({ onModelsChange, onModelsLoaded, selectedModels, modelsLoaded }) {
  const [models, setModels] = useState([]);
  const [loading, setLoading] = useState(false);
  const [downloading, setDownloading] = useState(false);
  const [downloadProgress, setDownloadProgress] = useState({});
  const [error, setError] = useState(null);
  const [machineCapabilities, setMachineCapabilities] = useState(null);
  const [modelCompatibility, setModelCompatibility] = useState({});
  const [showCompatibleOnly, setShowCompatibleOnly] = useState(false);
  const [selectedTags, setSelectedTags] = useState([]);
  const [sortBy, setSortBy] = useState('name');
  const [sortDirection, setSortDirection] = useState('asc');

  useEffect(() => {
    loadModels();
    loadMachineCapabilities();
  }, []);

  const loadModels = async () => {
    try {
      const data = await api.getModels();
      setModels(data);

      // Auto-select first pre-installed model if available
      const preInstalled = data.find(m => m.isBuiltIn && m.isDownloaded);
      if (preInstalled && selectedModels.length === 0) {
        onModelsChange([preInstalled]);
      }
    } catch (err) {
      setError('Failed to load models');
      console.error(err);
    }
  };

  const loadMachineCapabilities = async () => {
    try {
      const capabilities = await api.getMachineCapabilities();
      setMachineCapabilities(capabilities);

      // Load compatibility for all models
      const compatibility = await api.getAllModelsCompatibility();
      const compatibilityMap = {};
      compatibility.forEach(c => {
        compatibilityMap[c.modelId] = c;
      });
      setModelCompatibility(compatibilityMap);
    } catch (err) {
      console.error('Failed to load machine capabilities:', err);
    }
  };

  const handleModelToggle = (model) => {
    if (modelsLoaded) return; // Can't change selection when models are loaded

    const isSelected = selectedModels.some(m => m.id === model.id);
    if (isSelected) {
      onModelsChange(selectedModels.filter(m => m.id !== model.id));
    } else {
      onModelsChange([...selectedModels, model]);
    }
  };

  const handleDownloadModels = async () => {
    const modelsToDownload = selectedModels.filter(m => !m.isDownloaded);
    if (modelsToDownload.length === 0) {
      setError('All selected models are already downloaded');
      return;
    }

    setDownloading(true);
    setError(null);
    setDownloadProgress({});

    try {
      // Download models sequentially (to avoid overwhelming the system)
      for (const model of modelsToDownload) {
        setDownloadProgress(prev => ({ ...prev, [model.id]: 'downloading' }));

        try {
          await api.downloadModel(model.id);
          setDownloadProgress(prev => ({ ...prev, [model.id]: 'completed' }));
        } catch (err) {
          console.error(`Failed to download ${model.name}:`, err);
          setDownloadProgress(prev => ({ ...prev, [model.id]: 'failed' }));
          throw new Error(`Failed to download ${model.name}: ${err.message}`);
        }
      }

      // Refresh model list to update download status
      await loadModels();
      setError(null);
    } catch (err) {
      setError(err.message || 'Failed to download models');
      console.error(err);
    } finally {
      setDownloading(false);
    }
  };

  const handleLoadModels = async () => {
    if (selectedModels.length === 0) return;

    // Check if any models need to be downloaded
    const modelsToDownload = selectedModels.filter(m => !m.isDownloaded);
    if (modelsToDownload.length > 0) {
      setError(`Please download ${modelsToDownload.length} model(s) first before starting chat`);
      return;
    }

    setLoading(true);
    setError(null);

    try {
      // Load the first selected model into LLM service
      // Note: Backend currently supports loading one model at a time
      const firstModel = selectedModels[0];
      await api.loadModel(firstModel.id);

      // Mark models as loaded in UI
      onModelsLoaded();
      setError(null);
    } catch (err) {
      setError(err.message || 'Failed to load models');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const hasModelsToDownload = selectedModels.some(m => !m.isDownloaded);

  const handleSort = (column) => {
    if (sortBy === column) {
      setSortDirection(sortDirection === 'asc' ? 'desc' : 'asc');
    } else {
      setSortBy(column);
      setSortDirection('asc');
    }
  };

  const getPerformanceOrder = (performance) => {
    const order = { 'Fast': 4, 'Medium': 3, 'Medium-Slow': 2, 'Slow': 1 };
    return order[performance] || 0;
  };

  const getCompatibilityBadge = (modelId) => {
    const compat = modelCompatibility[modelId];
    if (!compat) return null;

    if (!compat.canRun) {
      return <span className="compat-badge compat-no">❌ Cannot Run</span>;
    }

    switch (compat.expectedPerformance) {
      case 'Fast':
        return <span className="compat-badge compat-fast">⚡ Fast</span>;
      case 'Medium':
        return <span className="compat-badge compat-medium">✓ Good</span>;
      case 'Medium-Slow':
        return <span className="compat-badge compat-medium-slow">⚠ Moderate</span>;
      case 'Slow':
        return <span className="compat-badge compat-slow">🐌 Slow</span>;
      default:
        return <span className="compat-badge compat-ok">✓ OK</span>;
    }
  };

  const getFilteredModels = () => {
    let filtered = models;

    // Filter by compatibility
    if (showCompatibleOnly) {
      filtered = filtered.filter(m => {
        const compat = modelCompatibility[m.id];
        return compat && compat.canRun;
      });
    }

    // Filter by selected tags
    if (selectedTags.length > 0) {
      filtered = filtered.filter(m => {
        return selectedTags.every(tag => m.tags && m.tags.includes(tag));
      });
    }

    return filtered;
  };

  const getSortedModels = (models) => {
    return [...models].sort((a, b) => {
      let compareA, compareB;

      switch (sortBy) {
        case 'name':
          compareA = a.name.toLowerCase();
          compareB = b.name.toLowerCase();
          break;
        case 'params':
          compareA = a.parameters.toLowerCase();
          compareB = b.parameters.toLowerCase();
          break;
        case 'context':
          compareA = a.recommendedContextSize || 0;
          compareB = b.recommendedContextSize || 0;
          break;
        case 'ram':
          compareA = a.minRamGB || 0;
          compareB = b.minRamGB || 0;
          break;
        case 'performance':
          const compatA = modelCompatibility[a.id];
          const compatB = modelCompatibility[b.id];
          compareA = compatA ? getPerformanceOrder(compatA.expectedPerformance) : 0;
          compareB = compatB ? getPerformanceOrder(compatB.expectedPerformance) : 0;
          break;
        case 'status':
          compareA = a.isDownloaded ? 1 : 0;
          compareB = b.isDownloaded ? 1 : 0;
          break;
        default:
          return 0;
      }

      if (compareA < compareB) return sortDirection === 'asc' ? -1 : 1;
      if (compareA > compareB) return sortDirection === 'asc' ? 1 : -1;
      return 0;
    });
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

  const formatContextSize = (size) => {
    if (size >= 1000) {
      return `${(size / 1000).toFixed(0)}K`;
    }
    return size.toString();
  };

  const formatSize = (bytes) => {
    return `${(bytes / (1024**3)).toFixed(1)} GB`;
  };

  const filteredModels = getSortedModels(getFilteredModels());

  return (
    <div className="model-selector">
      <div className="model-selector-header">
        <h3>Select Models for Chat {selectedModels.length > 0 && `(${selectedModels.length} selected)`}</h3>
        <p className="description">
          Choose one or more models to chat with
        </p>
      </div>

      {!modelsLoaded ? (
        <div className="model-section-table">
          {/* Inline Filters */}
          <div className="inline-filters">
            <label className="compact-filter-toggle">
              <input
                type="checkbox"
                checked={showCompatibleOnly}
                onChange={(e) => setShowCompatibleOnly(e.target.checked)}
              />
              <span>Compatible only</span>
            </label>
            {models.length > 0 && (
              <div className="inline-tag-filters">
                <span className="filter-label">Tags:</span>
                {getAllAvailableTags().map(tag => (
                  <button
                    key={tag}
                    className={`inline-tag-button ${selectedTags.includes(tag) ? 'selected' : ''}`}
                    onClick={() => toggleTag(tag)}
                    disabled={modelsLoaded}
                  >
                    {tag}
                  </button>
                ))}
                {selectedTags.length > 0 && (
                  <button
                    className="clear-filters-button"
                    onClick={() => setSelectedTags([])}
                    disabled={modelsLoaded}
                  >
                    ✕ Clear
                  </button>
                )}
              </div>
            )}
          </div>
          <div className="model-table">
            <div className="model-table-header">
              <div className="col-select"></div>
              <div className="col-model-name sortable" onClick={() => handleSort('name')}>
                Model {sortBy === 'name' && (sortDirection === 'asc' ? '↑' : '↓')}
              </div>
              <div className="col-params sortable" onClick={() => handleSort('params')}>
                Parameters {sortBy === 'params' && (sortDirection === 'asc' ? '↑' : '↓')}
              </div>
              <div className="col-context sortable" onClick={() => handleSort('context')}>
                Context {sortBy === 'context' && (sortDirection === 'asc' ? '↑' : '↓')}
              </div>
              <div className="col-ram sortable" onClick={() => handleSort('ram')}>
                RAM {sortBy === 'ram' && (sortDirection === 'asc' ? '↑' : '↓')}
              </div>
              <div className="col-perf sortable" onClick={() => handleSort('performance')}>
                Performance {sortBy === 'performance' && (sortDirection === 'asc' ? '↑' : '↓')}
              </div>
              <div className="col-status-select sortable" onClick={() => handleSort('status')}>
                Status {sortBy === 'status' && (sortDirection === 'asc' ? '↑' : '↓')}
              </div>
            </div>
            <div className="model-table-body">
              {filteredModels.map((model) => {
                const isSelected = selectedModels.some(m => m.id === model.id);
                const progress = downloadProgress[model.id];
                const compat = modelCompatibility[model.id];
                const isIncompatible = compat && !compat.canRun;

                return (
                  <div
                    key={model.id}
                    className={`model-table-row ${isSelected ? 'selected' : ''} ${isIncompatible ? 'incompatible' : ''}`}
                    onClick={() => !loading && !downloading && !isIncompatible && handleModelToggle(model)}
                  >
                    <div className="col-select">
                      <input
                        type="checkbox"
                        checked={isSelected}
                        onChange={() => handleModelToggle(model)}
                        disabled={loading || downloading || isIncompatible}
                        onClick={(e) => e.stopPropagation()}
                      />
                    </div>
                    <div className="col-model-name">
                      <div className="model-name-text">{model.name}</div>
                      <div className="model-tags">
                        {model.tags && model.tags.map(tag => (
                          <span key={tag} className="model-tag">{tag}</span>
                        ))}
                      </div>
                    </div>
                    <div className="col-params">{model.parameters}</div>
                    <div className="col-context">{formatContextSize(model.recommendedContextSize)} ctx</div>
                    <div className="col-ram">{model.minRamGB}GB</div>
                    <div className="col-perf">
                      {getCompatibilityBadge(model.id)}
                    </div>
                    <div className="col-status-select">
                      {progress === 'downloading' && <span className="status-text downloading">⏳ Downloading...</span>}
                      {progress === 'completed' && <span className="status-text completed">✓ Downloaded</span>}
                      {progress === 'failed' && <span className="status-text failed">❌ Failed</span>}
                      {!progress && model.isDownloaded && <span className="status-text ready">✓ Ready</span>}
                      {!progress && !model.isDownloaded && <span className="status-text not-downloaded">📥 {formatSize(model.sizeBytes)}</span>}
                    </div>
                  </div>
                );
              })}
            </div>
          </div>
        </div>
      ) : (
        <div className="loaded-models">
          <h3>Models Loaded</h3>
          <div className="loaded-models-list">
            {selectedModels.map((model) => (
              <div key={model.id} className="loaded-model-tag">
                ✓ {model.name}
              </div>
            ))}
          </div>
        </div>
      )}

      {selectedModels.length > 0 && !modelsLoaded && (
        <div className="button-group">
          {hasModelsToDownload && (
            <button
              onClick={handleDownloadModels}
              disabled={loading || downloading}
              className="download-button"
            >
              {downloading ? 'Downloading Models...' : `Download ${selectedModels.filter(m => !m.isDownloaded).length} Model${selectedModels.filter(m => !m.isDownloaded).length > 1 ? 's' : ''}`}
            </button>
          )}
          <button
            onClick={handleLoadModels}
            disabled={loading || downloading || hasModelsToDownload}
            className="load-button"
          >
            {loading ? 'Loading...' : `Start Chatting with ${selectedModels.length} Model${selectedModels.length > 1 ? 's' : ''}`}
          </button>
        </div>
      )}

      {error && <div className="error-message">{error}</div>}
    </div>
  );
}
