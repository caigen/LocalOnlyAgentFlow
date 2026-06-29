import { useState, useEffect } from 'react';
import { api } from '../services/api';
import './EnhancedModelSelector.css';

export default function EnhancedModelSelector({
  onConfigChange,
  onModelsLoaded,
  config,
  modelsLoaded
}) {
  const [models, setModels] = useState([]);
  const [loading, setLoading] = useState(false);
  const [downloading, setDownloading] = useState(false);
  const [downloadProgress, setDownloadProgress] = useState({});
  const [error, setError] = useState(null);
  const [machineCapabilities, setMachineCapabilities] = useState(null);
  const [modelCompatibility, setModelCompatibility] = useState({});

  // Separate filter states for each section
  const [enhancerFilters, setEnhancerFilters] = useState({ showCompatibleOnly: false, selectedTags: [] });
  const [reviewerFilters, setReviewerFilters] = useState({ showCompatibleOnly: false, selectedTags: [] });
  const [chatFilters, setChatFilters] = useState({ showCompatibleOnly: false, selectedTags: [] });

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

      // Auto-select downloaded models if available
      const downloadedModels = data.filter(m => m.isDownloaded);

      if (!config.enhancerModel && downloadedModels.length > 0) {
        onConfigChange({
          ...config,
          enhancerModel: downloadedModels[0],
          reviewerModel: downloadedModels.length > 1 ? downloadedModels[1] : downloadedModels[0],
          chatModels: downloadedModels.length > 2 ? [downloadedModels[2]] : downloadedModels.length > 0 ? [downloadedModels[0]] : []
        });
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

  const handleEnhancerChange = (model) => {
    if (modelsLoaded) return;
    onConfigChange({ ...config, enhancerModel: model });
  };

  const handleReviewerChange = (model) => {
    if (modelsLoaded) return;
    onConfigChange({ ...config, reviewerModel: model });
  };

  const handleChatModelToggle = (model) => {
    if (modelsLoaded) return;

    const isSelected = config.chatModels.some(m => m.id === model.id);
    if (isSelected) {
      onConfigChange({
        ...config,
        chatModels: config.chatModels.filter(m => m.id !== model.id)
      });
    } else {
      onConfigChange({
        ...config,
        chatModels: [...config.chatModels, model]
      });
    }
  };

  const handleEnableReviewChange = (e) => {
    if (modelsLoaded) return;
    onConfigChange({ ...config, enableReview: e.target.checked });
  };

  const getAllSelectedModels = () => {
    const selected = [];
    if (config.enhancerModel) selected.push(config.enhancerModel);
    if (config.enableReview && config.reviewerModel) selected.push(config.reviewerModel);
    config.chatModels.forEach(m => {
      if (!selected.find(s => s.id === m.id)) {
        selected.push(m);
      }
    });
    return selected;
  };

  const handleDownload = async () => {
    const modelsToDownload = getAllSelectedModels().filter(m => !m.isDownloaded);

    if (modelsToDownload.length === 0) {
      return;
    }

    setDownloading(true);
    const newProgress = {};

    for (const model of modelsToDownload) {
      try {
        newProgress[model.id] = 'downloading';
        setDownloadProgress({ ...newProgress });

        await api.downloadModel(model.id);

        newProgress[model.id] = 'completed';
        setDownloadProgress({ ...newProgress });
      } catch (err) {
        newProgress[model.id] = 'failed';
        setDownloadProgress({ ...newProgress });
        console.error(`Failed to download ${model.id}:`, err);
      }
    }

    setDownloading(false);
    await loadModels(); // Refresh model list
  };

  const handleLoadModels = async () => {
    const modelsToLoad = getAllSelectedModels();

    if (modelsToLoad.length === 0 || modelsToLoad.some(m => !m.isDownloaded)) {
      setError('All selected models must be downloaded first');
      return;
    }

    setLoading(true);
    setError(null);

    try {
      // Load all models
      for (const model of modelsToLoad) {
        await api.loadModel(model.id);
      }

      if (onModelsLoaded) {
        onModelsLoaded();
      }
    } catch (err) {
      setError(err.message || 'Failed to load models');
      console.error(err);
    } finally {
      setLoading(false);
    }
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

  const getFilteredModels = (filters) => {
    let filtered = models;

    // Filter by compatibility
    if (filters.showCompatibleOnly) {
      filtered = filtered.filter(m => {
        const compat = modelCompatibility[m.id];
        return compat && compat.canRun;
      });
    }

    // Filter by selected tags
    if (filters.selectedTags.length > 0) {
      filtered = filtered.filter(m => {
        return filters.selectedTags.every(tag => m.tags && m.tags.includes(tag));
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

  const toggleTag = (tag, filters, setFilters) => {
    setFilters(prev => ({
      ...prev,
      selectedTags: prev.selectedTags.includes(tag)
        ? prev.selectedTags.filter(t => t !== tag)
        : [...prev.selectedTags, tag]
    }));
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

  const renderModelTable = (title, description, models, selectedModel, selectionType, onSelect, filters, setFilters) => {
    return (
      <div className="model-section-table">
        <div className="section-header-table">
          <h3>{title}</h3>
          <p className="section-desc">{description}</p>
        </div>
        {/* Inline Filters */}
        <div className="inline-filters">
          <label className="compact-filter-toggle">
            <input
              type="checkbox"
              checked={filters.showCompatibleOnly}
              onChange={(e) => setFilters(prev => ({ ...prev, showCompatibleOnly: e.target.checked }))}
            />
            <span>Compatible only</span>
          </label>
          <div className="inline-tag-filters">
            <span className="filter-label">Tags:</span>
            {getAllAvailableTags().map(tag => (
              <button
                key={tag}
                className={`inline-tag-button ${filters.selectedTags.includes(tag) ? 'selected' : ''}`}
                onClick={() => toggleTag(tag, filters, setFilters)}
                disabled={modelsLoaded}
              >
                {tag}
              </button>
            ))}
            {filters.selectedTags.length > 0 && (
              <button
                className="clear-filters-button"
                onClick={() => setFilters(prev => ({ ...prev, selectedTags: [] }))}
                disabled={modelsLoaded}
              >
                ✕ Clear
              </button>
            )}
          </div>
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
            {models.map((model) => {
              const isSelected = selectionType === 'radio'
                ? selectedModel?.id === model.id
                : selectedModel.some(m => m.id === model.id);
              const progress = downloadProgress[model.id];
              const compat = modelCompatibility[model.id];
              const isIncompatible = compat && !compat.canRun;

              return (
                <div
                  key={model.id}
                  className={`model-table-row ${isSelected ? 'selected' : ''} ${isIncompatible ? 'incompatible' : ''}`}
                  onClick={() => !loading && !downloading && !isIncompatible && onSelect(model)}
                >
                  <div className="col-select">
                    <input
                      type={selectionType}
                      name={title}
                      checked={isSelected}
                      onChange={() => onSelect(model)}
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
    );
  };

  // Get filtered models for each section
  const enhancerFilteredModels = getSortedModels(getFilteredModels(enhancerFilters));
  const reviewerFilteredModels = getSortedModels(getFilteredModels(reviewerFilters));
  const chatFilteredModels = getSortedModels(getFilteredModels(chatFilters));

  const allModels = getAllSelectedModels();
  const hasModelsToDownload = allModels.some(m => !m.isDownloaded);

  return (
    <div className="enhanced-model-selector">
      <div className="selector-header">
        <h2>Configure Prompt Enhancement Flow</h2>
        <p className="description">
          Select models for prompt enhancement, review, and chat
        </p>
      </div>

      {!modelsLoaded ? (
        <div className="selector-content">
          {/* Enhancer Model Selection */}
          {renderModelTable(
            "1. Prompt Enhancer Model",
            "Identifies intention and enhances your prompt",
            enhancerFilteredModels,
            config.enhancerModel,
            "radio",
            handleEnhancerChange,
            enhancerFilters,
            setEnhancerFilters
          )}

          {/* Enable Review Toggle */}
          <div className="review-toggle">
            <label>
              <input
                type="checkbox"
                checked={config.enableReview}
                onChange={handleEnableReviewChange}
                disabled={loading || downloading}
              />
              <span>Enable prompt review (recommended)</span>
            </label>
          </div>

          {/* Reviewer Model Selection */}
          {config.enableReview && renderModelTable(
            "2. Prompt Reviewer Model",
            "Reviews and refines the enhanced prompt",
            reviewerFilteredModels,
            config.reviewerModel,
            "radio",
            handleReviewerChange,
            reviewerFilters,
            setReviewerFilters
          )}

          {/* Chat Model Selection */}
          {renderModelTable(
            config.enableReview ? "3. Chat Models (Multiple Allowed)" : "2. Chat Models (Multiple Allowed)",
            "Select one or more models for final chat responses",
            chatFilteredModels,
            config.chatModels,
            "checkbox",
            handleChatModelToggle,
            chatFilters,
            setChatFilters
          )}

          {/* Action Buttons */}
          {error && <div className="error-message">{error}</div>}

          <div className="button-group">
            <button
              className="download-button"
              onClick={handleDownload}
              disabled={!hasModelsToDownload || downloading || loading}
            >
              {downloading ? 'Downloading...' : `Download Models (${allModels.filter(m => !m.isDownloaded).length})`}
            </button>
            <button
              className="load-button"
              onClick={handleLoadModels}
              disabled={hasModelsToDownload || loading || downloading}
            >
              {loading ? 'Loading...' : 'Load Models & Start'}
            </button>
          </div>
        </div>
      ) : (
        <div className="loaded-config">
          <h3>Configuration Loaded</h3>
          <div className="config-summary">
            <div className="config-item">
              <strong>Enhancer Model:</strong> {config.enhancerModel.name}
            </div>
            {config.enableReview && (
              <div className="config-item">
                <strong>Reviewer Model:</strong> {config.reviewerModel.name}
              </div>
            )}
            <div className="config-item">
              <strong>Chat Models:</strong> {config.chatModels.map(m => m.name).join(', ')}
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
