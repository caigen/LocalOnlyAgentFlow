import { useState, useRef, useEffect } from 'react';
import { api } from '../services/api';
import MessageList from './MessageList';
import MessageInput from './MessageInput';
import ModelSelector from './ModelSelector';
import './Chat.css';

export default function Chat() {
  const [messages, setMessages] = useState([]);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState(null);
  const [selectedModels, setSelectedModels] = useState([]);
  const [modelsLoaded, setModelsLoaded] = useState(false);
  const messagesEndRef = useRef(null);

  const scrollToBottom = () => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  };

  useEffect(() => {
    scrollToBottom();
  }, [messages]);

  const handleSendMessage = async (content) => {
    if (!content.trim() || !modelsLoaded) return;

    const userMessage = { role: 'user', content };
    const newMessages = [...messages, userMessage];
    setMessages(newMessages);
    setIsLoading(true);
    setError(null);

    try {
      // Load all models first (if not already loaded)
      await Promise.all(
        selectedModels.map(model => api.loadModel(model.id).catch(err => {
          console.warn(`Failed to load model ${model.id}:`, err);
          return { alreadyLoaded: false };
        }))
      );

      // Send message to all loaded models in parallel
      // ModelRouter handles multiple models efficiently without load/unload cycles
      const responses = await Promise.all(
        selectedModels.map(async (model) => {
          try {
            // Send the chat message to this specific model
            const response = await api.sendChatMessage(model.id, newMessages, { maxTokens: 4096 });

            // Add model information to the response
            return {
              model: model,
              message: {
                ...response.message,
                truncated: response.finishedByMaxTokens,
                tokensGenerated: response.tokensGenerated,
                modelName: model.name,
                modelId: model.id
              },
              error: null
            };
          } catch (err) {
            return {
              model: model,
              message: null,
              error: err.message
            };
          }
        })
      );

      // Add all assistant messages
      const assistantMessages = responses
        .filter(r => r.message)
        .map(r => r.message);

      setMessages([...newMessages, ...assistantMessages]);

      // Check for truncation warnings
      const truncated = responses.filter(r => r.message?.truncated);
      if (truncated.length > 0) {
        setError(`⚠️ ${truncated.length} response(s) truncated (reached 4096 token limit). Consider starting a new chat.`);
      }

      // Check for errors
      const errors = responses.filter(r => r.error);
      if (errors.length > 0) {
        const errorMsg = errors.map(e => `${e.model.name}: ${e.error}`).join('; ');
        setError(prevError => prevError ? `${prevError}; ${errorMsg}` : errorMsg);
      }
    } catch (err) {
      setError(err.message);
      console.error('Error sending message:', err);
    } finally {
      setIsLoading(false);
    }
  };

  const handleModelsChange = (models) => {
    setSelectedModels(models);
    setModelsLoaded(false);
    setMessages([]);
  };

  const handleModelsLoaded = () => {
    setModelsLoaded(true);
    const modelNames = selectedModels.map(m => m.name).join(', ');
    setMessages([
      {
        role: 'assistant',
        content: `Hello! You're now chatting with ${selectedModels.length} model${selectedModels.length > 1 ? 's' : ''}: ${modelNames}. Your messages will be sent to all selected models. How can I help you today?`,
      },
    ]);
  };

  const handleClearChat = () => {
    setMessages([]);
    if (modelsLoaded && selectedModels.length > 0) {
      const modelNames = selectedModels.map(m => m.name).join(', ');
      setMessages([
        {
          role: 'assistant',
          content: `Chat cleared. Still chatting with: ${modelNames}. How can I help you?`,
        },
      ]);
    }
  };

  const handleChangeModel = () => {
    setModelsLoaded(false);
    setMessages([]);
    setError(null);
  };

  return (
    <div className="chat-container">
      {!modelsLoaded ? (
        <div className="model-selection-view">
          <ModelSelector
            onModelsChange={handleModelsChange}
            onModelsLoaded={handleModelsLoaded}
            selectedModels={selectedModels}
            modelsLoaded={modelsLoaded}
          />
        </div>
      ) : (
        <>
          <div className="chat-header">
            <div className="chat-title">
              <h2>Chat - {selectedModels.map(m => m.name).join(', ')}</h2>
            </div>
          </div>

          <div className="chat-content">
            <MessageList
              messages={messages}
              isLoading={isLoading}
              messagesEndRef={messagesEndRef}
            />
            {error && <div className="error-message">{error}</div>}
          </div>

          <div className="chat-footer">
            <MessageInput
              onSend={handleSendMessage}
              disabled={isLoading}
            />
            <div className="footer-buttons">
              <button className="clear-button" onClick={handleClearChat}>
                Clear Chat
              </button>
              <button className="change-model-button" onClick={handleChangeModel}>
                Change Models
              </button>
            </div>
          </div>
        </>
      )}
    </div>
  );
}
