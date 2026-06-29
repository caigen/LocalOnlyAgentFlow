import { useState, useEffect } from 'react';
import { api } from '../services/api';
import './Welcome.css';

function Welcome() {
  const [capabilities, setCapabilities] = useState(null);
  const [models, setModels] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const [caps, modelData] = await Promise.all([
        api.getMachineCapabilities(),
        api.getModels()
      ]);
      setCapabilities(caps);
      setModels(modelData);
    } catch (err) {
      console.error('Failed to load data:', err);
    } finally {
      setLoading(false);
    }
  };

  const downloadedCount = models.filter(m => m.isDownloaded).length;
  const totalCount = models.length;

  if (loading) {
    return (
      <div className="welcome-page">
        <div className="loading">Loading...</div>
      </div>
    );
  }

  return (
    <div className="welcome-page">
      <div className="welcome-header">
        <h1>🚀 Welcome to Local Agent Flow</h1>
        <p className="tagline">
          Run powerful AI models locally on your machine with complete privacy and control
        </p>
      </div>

      <div className="welcome-content">
        {/* Quick Stats */}
        <div className="stats-section">
          <div className="stat-card">
            <div className="stat-icon">💻</div>
            <div className="stat-content">
              <div className="stat-label">Your Machine</div>
              <div className="stat-value">
                {capabilities?.totalRamGB}GB RAM • {capabilities?.cpuCores} Cores
              </div>
              {capabilities?.hasGpu && (
                <div className="stat-meta">{capabilities.gpuName}</div>
              )}
            </div>
          </div>

          <div className="stat-card">
            <div className="stat-icon">📦</div>
            <div className="stat-content">
              <div className="stat-label">Models Available</div>
              <div className="stat-value">{totalCount} Models</div>
              <div className="stat-meta">{downloadedCount} Downloaded</div>
            </div>
          </div>

          <div className="stat-card">
            <div className="stat-icon">🎯</div>
            <div className="stat-content">
              <div className="stat-label">Use Cases</div>
              <div className="stat-value">3 Categories</div>
              <div className="stat-meta">Chat • Coding • Vision</div>
            </div>
          </div>
        </div>

        {/* Features */}
        <div className="features-section">
          <h2>What You Can Do</h2>
          <div className="features-grid">
            <div className="feature-card">
              <div className="feature-icon">🤖</div>
              <h3>Prompt Enhancement Flow</h3>
              <p>
                Select multiple models to work together: one enhances your prompt,
                another reviews it, and chat models provide the final response.
              </p>
              <div className="feature-tags">
                <span className="feature-tag">Multi-Model</span>
                <span className="feature-tag">Quality Focused</span>
              </div>
            </div>

            <div className="feature-card">
              <div className="feature-icon">💬</div>
              <h3>Standard Chat</h3>
              <p>
                Direct conversation with any AI model. Choose from chat, coding,
                or vision models for your specific needs.
              </p>
              <div className="feature-tags">
                <span className="feature-tag">Simple</span>
                <span className="feature-tag">Fast</span>
              </div>
            </div>

            <div className="feature-card">
              <div className="feature-icon">📊</div>
              <h3>Machine Info</h3>
              <p>
                See which models can run on your hardware with performance
                predictions and compatibility analysis.
              </p>
              <div className="feature-tags">
                <span className="feature-tag">Smart</span>
                <span className="feature-tag">Optimized</span>
              </div>
            </div>
          </div>
        </div>

        {/* Getting Started */}
        <div className="getting-started">
          <h2>Getting Started</h2>
          <div className="steps-container">
            <div className="step">
              <div className="step-number">1</div>
              <div className="step-content">
                <h4>Check Machine Info</h4>
                <p>View your hardware capabilities and see which models are compatible</p>
              </div>
            </div>

            <div className="step">
              <div className="step-number">2</div>
              <div className="step-content">
                <h4>Choose Your Mode</h4>
                <p>Select between Prompt Enhancement Flow or Standard Chat</p>
              </div>
            </div>

            <div className="step">
              <div className="step-number">3</div>
              <div className="step-content">
                <h4>Select & Download Models</h4>
                <p>Pick models that match your needs and download them</p>
              </div>
            </div>

            <div className="step">
              <div className="step-number">4</div>
              <div className="step-content">
                <h4>Start Chatting</h4>
                <p>Load models and begin your AI-powered conversations</p>
              </div>
            </div>
          </div>
        </div>

        {/* Model Categories */}
        <div className="categories-section">
          <h2>Model Categories</h2>
          <div className="categories-grid">
            <div className="category-card chat">
              <div className="category-icon">💬</div>
              <h3>Chat Models</h3>
              <p>General conversation and task assistance</p>
              <div className="category-examples">
                Qwen2.5, TinyLlama, Phi-3, Mistral, Gemma
              </div>
            </div>

            <div className="category-card coding">
              <div className="category-icon">💻</div>
              <h3>Coding Models</h3>
              <p>Code generation, debugging, and explanation</p>
              <div className="category-examples">
                Qwen2.5-Coder, DeepSeek-Coder, CodeLlama, StarCoder
              </div>
            </div>

            <div className="category-card vision">
              <div className="category-icon">👁️</div>
              <h3>Vision Models</h3>
              <p>Image understanding and visual reasoning</p>
              <div className="category-examples">
                Qwen2-VL, LLaVA, MiniCPM-V
              </div>
            </div>
          </div>
        </div>

        {/* Privacy Notice */}
        <div className="privacy-notice">
          <div className="privacy-icon">🔒</div>
          <div className="privacy-content">
            <h3>Complete Privacy</h3>
            <p>
              All models run entirely on your local machine. Your data never leaves
              your computer, ensuring complete privacy and security.
            </p>
          </div>
        </div>
      </div>
    </div>
  );
}

export default Welcome;
