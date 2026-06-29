import { useState } from 'react';
import { api } from '../services/api';
import EnhancedModelSelector from './EnhancedModelSelector';
import MessageInput from './MessageInput';
import SplitView from './SplitView';
import './EnhancedChat.css';

export default function EnhancedChat() {
  const [config, setConfig] = useState({
    enhancerModel: null,
    reviewerModel: null,
    chatModels: [],
    enableReview: true,
  });

  const [modelsLoaded, setModelsLoaded] = useState(false);
  const [isProcessing, setIsProcessing] = useState(false);
  const [error, setError] = useState(null);

  // Enhancement data
  const [enhancementData, setEnhancementData] = useState(null);

  // Chat messages
  const [baselineMessages, setBaselineMessages] = useState([]);
  const [enhancedMessages, setEnhancedMessages] = useState([]);

  const handleSendMessage = async (message) => {
    if (!message.trim()) return;

    setIsProcessing(true);
    setError(null);

    try {
      // Step 1: Enhance the prompt
      const enhancement = await api.enhancePrompt(
        message,
        config.enhancerModel.id,
        config.reviewerModel?.id,
        config.enableReview
      );

      setEnhancementData({
        rawPrompt: message,
        enhancedPrompt: enhancement.enhancedPrompt,
        reviewedPrompt: enhancement.reviewedPrompt,
        identifiedIntention: enhancement.identifiedIntention,
        identifiedPurpose: enhancement.identifiedPurpose,
        reviewComments: enhancement.reviewComments,
        enhancementTokens: enhancement.enhancementTokens,
        reviewTokens: enhancement.reviewTokens,
        totalProcessingTimeMs: enhancement.totalProcessingTimeMs,
        enhancerModel: config.enhancerModel.name,
        reviewerModel: config.reviewerModel?.name,
      });

      // Step 2: Send to chat models - both baseline and enhanced in parallel
      const baselinePromises = config.chatModels.map(async (model) => {
        const response = await api.sendChatMessage(model.id, [
          { role: 'user', content: message }
        ]);
        return {
          modelName: model.name,
          modelId: model.id,
          content: response.message.content,
          tokensGenerated: response.tokensGenerated,
          finishedByMaxTokens: response.finishedByMaxTokens,
        };
      });

      const enhancedPromises = config.chatModels.map(async (model) => {
        // Always use enhanced prompt, review is just for display/validation
        const finalPrompt = enhancement.enhancedPrompt;
        const response = await api.sendChatMessage(model.id, [
          { role: 'user', content: finalPrompt }
        ]);
        return {
          modelName: model.name,
          modelId: model.id,
          content: response.message.content,
          tokensGenerated: response.tokensGenerated,
          finishedByMaxTokens: response.finishedByMaxTokens,
        };
      });

      const [baselineResults, enhancedResults] = await Promise.all([
        Promise.all(baselinePromises),
        Promise.all(enhancedPromises),
      ]);

      setBaselineMessages(baselineResults);
      setEnhancedMessages(enhancedResults);

    } catch (err) {
      setError(err.message || 'Failed to process message');
      console.error(err);
    } finally {
      setIsProcessing(false);
    }
  };

  const handleNewChat = () => {
    setEnhancementData(null);
    setBaselineMessages([]);
    setEnhancedMessages([]);
    setError(null);
  };

  return (
    <div className="enhanced-chat">
      {!modelsLoaded ? (
        <EnhancedModelSelector
          config={config}
          onConfigChange={setConfig}
          onModelsLoaded={() => setModelsLoaded(true)}
          modelsLoaded={modelsLoaded}
        />
      ) : (
        <div className="chat-container">
          <div className="chat-header">
            <div className="header-title">
              <h2>Enhanced Prompt Chat</h2>
              <p className="subtitle">
                Compare baseline vs enhanced prompt results
              </p>
            </div>
            <button className="new-chat-button" onClick={handleNewChat}>
              New Chat
            </button>
          </div>

          {error && (
            <div className="error-banner">
              <strong>Error:</strong> {error}
            </div>
          )}

          <div className="chat-content">
            {enhancementData ? (
              <SplitView
                enhancementData={enhancementData}
                baselineMessages={baselineMessages}
                enhancedMessages={enhancedMessages}
              />
            ) : (
              <div className="welcome-screen">
                <div className="welcome-content">
                  <h3>Ready to Chat!</h3>
                  <p>Your models are loaded and ready to go.</p>
                  <div className="loaded-models-summary">
                    <div className="summary-item">
                      <span className="label">Enhancer:</span>
                      <span className="value">{config.enhancerModel?.name}</span>
                    </div>
                    {config.enableReview && (
                      <div className="summary-item">
                        <span className="label">Reviewer:</span>
                        <span className="value">{config.reviewerModel?.name}</span>
                      </div>
                    )}
                    <div className="summary-item">
                      <span className="label">Chat Models:</span>
                      <span className="value">{config.chatModels.map(m => m.name).join(', ')}</span>
                    </div>
                  </div>
                  <p className="instruction">
                    Type your message below to see how prompt enhancement improves responses!
                  </p>
                </div>
              </div>
            )}
          </div>

          <div className="input-container">
            <MessageInput
              onSend={handleSendMessage}
              disabled={isProcessing}
            />
            {isProcessing && (
              <div className="processing-indicator">
                <div className="spinner"></div>
                <span>
                  {!enhancementData
                    ? 'Enhancing your prompt...'
                    : 'Getting responses from models...'}
                </span>
              </div>
            )}
          </div>
        </div>
      )}
    </div>
  );
}
