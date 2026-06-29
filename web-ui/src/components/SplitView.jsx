import { useState } from 'react';
import ReactMarkdown from 'react-markdown';
import './SplitView.css';

export default function SplitView({ enhancementData, baselineMessages, enhancedMessages }) {
  const [showDetails, setShowDetails] = useState(true);

  return (
    <div className="split-view">
      <div className="split-view-header">
        <h3>Comparison View</h3>
        <button
          className="toggle-details"
          onClick={() => setShowDetails(!showDetails)}
        >
          {showDetails ? 'Hide' : 'Show'} Enhancement Details
        </button>
      </div>

      <div className="split-container">
        {/* Baseline Flow (Left) */}
        <div className="flow-panel baseline-flow">
          <div className="panel-header">
            <h4>Baseline Flow</h4>
            <span className="flow-badge baseline">Direct</span>
          </div>

          <div className="flow-content">
            {/* Raw Prompt */}
            <div className="flow-step">
              <div className="step-header">
                <span className="step-number">1</span>
                <span className="step-title">Raw Prompt</span>
              </div>
              <div className="step-content prompt-box">
                {enhancementData?.rawPrompt || 'No prompt yet'}
              </div>
            </div>

            {/* Arrow */}
            <div className="flow-arrow">↓</div>

            {/* Chat Results */}
            <div className="flow-step">
              <div className="step-header">
                <span className="step-number">2</span>
                <span className="step-title">Chat Results</span>
              </div>
              <div className="step-content results-box">
                {baselineMessages.length > 0 ? (
                  baselineMessages.map((msg, idx) => (
                    <div key={idx} className="message-item">
                      <div className="message-header">
                        <strong>{msg.modelName}</strong>
                        {msg.tokensGenerated && (
                          <span className="token-count">{msg.tokensGenerated} tokens</span>
                        )}
                      </div>
                      <div className="message-content">
                        <ReactMarkdown>{msg.content}</ReactMarkdown>
                      </div>
                    </div>
                  ))
                ) : (
                  <div className="placeholder">Chat results will appear here</div>
                )}
              </div>
            </div>
          </div>
        </div>

        {/* Enhanced Flow (Right) */}
        <div className="flow-panel enhanced-flow">
          <div className="panel-header">
            <h4>Enhanced Flow</h4>
            <span className="flow-badge enhanced">Enhanced</span>
          </div>

          <div className="flow-content">
            {/* Raw Prompt */}
            <div className="flow-step">
              <div className="step-header">
                <span className="step-number">1</span>
                <span className="step-title">Raw Prompt</span>
              </div>
              <div className="step-content prompt-box">
                {enhancementData?.rawPrompt || 'No prompt yet'}
              </div>
            </div>

            {/* Arrow */}
            <div className="flow-arrow">
              ↓
              {enhancementData?.enhancedPrompt && showDetails && (
                <div className="arrow-label">
                  {enhancementData.enhancerModel}
                </div>
              )}
            </div>

            {/* Enhanced Prompt */}
            {enhancementData?.enhancedPrompt && (
              <>
                <div className="flow-step">
                  <div className="step-header">
                    <span className="step-number">2</span>
                    <span className="step-title">Enhanced Prompt</span>
                  </div>
                  <div className="step-content enhanced-box">
                    <div className="enhanced-text">{enhancementData.enhancedPrompt}</div>
                    {showDetails && (
                      <div className="enhancement-details">
                        <div className="detail-item">
                          <strong>Intention:</strong> {enhancementData.identifiedIntention}
                        </div>
                        <div className="detail-item">
                          <strong>Purpose:</strong> {enhancementData.identifiedPurpose}
                        </div>
                      </div>
                    )}
                  </div>
                </div>

                {/* Arrow */}
                {enhancementData.reviewedPrompt && (
                  <div className="flow-arrow">
                    ↓
                    {showDetails && (
                      <div className="arrow-label">
                        {enhancementData.reviewerModel}
                      </div>
                    )}
                  </div>
                )}
              </>
            )}

            {/* Reviewed Prompt */}
            {enhancementData?.reviewedPrompt && enhancementData.reviewedPrompt !== enhancementData.enhancedPrompt && (
              <>
                <div className="flow-step">
                  <div className="step-header">
                    <span className="step-number">3</span>
                    <span className="step-title">Reviewed Prompt</span>
                  </div>
                  <div className="step-content reviewed-box">
                    <div className="reviewed-text">{enhancementData.reviewedPrompt}</div>
                    {showDetails && enhancementData.reviewComments && (
                      <div className="review-comments">
                        <strong>Review:</strong> {enhancementData.reviewComments}
                      </div>
                    )}
                  </div>
                </div>

                {/* Arrow */}
                <div className="flow-arrow">↓</div>
              </>
            )}

            {/* Chat Results */}
            {(enhancementData?.reviewedPrompt || enhancementData?.enhancedPrompt) && (
              <div className="flow-step">
                <div className="step-header">
                  <span className="step-number">{enhancementData.reviewedPrompt !== enhancementData.enhancedPrompt ? '4' : '3'}</span>
                  <span className="step-title">Chat Results</span>
                </div>
                <div className="step-content results-box">
                  {enhancedMessages.length > 0 ? (
                    enhancedMessages.map((msg, idx) => (
                      <div key={idx} className="message-item">
                        <div className="message-header">
                          <strong>{msg.modelName}</strong>
                          {msg.tokensGenerated && (
                            <span className="token-count">{msg.tokensGenerated} tokens</span>
                          )}
                        </div>
                        <div className="message-content">
                          <ReactMarkdown>{msg.content}</ReactMarkdown>
                        </div>
                      </div>
                    ))
                  ) : (
                    <div className="placeholder">Chat results will appear here</div>
                  )}
                </div>
              </div>
            )}
          </div>
        </div>
      </div>

      {/* Processing Stats */}
      {enhancementData && showDetails && (
        <div className="processing-stats">
          <div className="stat-item">
            <span className="stat-label">Enhancement Tokens:</span>
            <span className="stat-value">{enhancementData.enhancementTokens || 0}</span>
          </div>
          <div className="stat-item">
            <span className="stat-label">Review Tokens:</span>
            <span className="stat-value">{enhancementData.reviewTokens || 0}</span>
          </div>
          <div className="stat-item">
            <span className="stat-label">Total Processing:</span>
            <span className="stat-value">{enhancementData.totalProcessingTimeMs || 0}ms</span>
          </div>
        </div>
      )}
    </div>
  );
}
