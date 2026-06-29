import ReactMarkdown from 'react-markdown';
import './MessageList.css';

export default function MessageList({ messages, isLoading, messagesEndRef }) {
  return (
    <div className="message-list">
      {messages.map((message, index) => (
        <div
          key={index}
          className={`message ${message.role === 'user' ? 'user-message' : 'assistant-message'}`}
        >
          <div className="message-role">
            {message.role === 'user' ? '👤 You' : `🤖 ${message.modelName || 'Assistant'}`}
            {message.truncated && (
              <span className="truncated-badge" title="Response was truncated at token limit">
                ⚠️ Truncated
              </span>
            )}
          </div>
          <div className="message-content">
            <ReactMarkdown>{message.content}</ReactMarkdown>
            {message.tokensGenerated && (
              <div className="token-count">{message.tokensGenerated} tokens</div>
            )}
          </div>
        </div>
      ))}
      {isLoading && (
        <div className="message assistant-message loading">
          <div className="message-role">🤖 Assistant</div>
          <div className="message-content">
            <div className="typing-indicator">
              <span></span>
              <span></span>
              <span></span>
            </div>
          </div>
        </div>
      )}
      <div ref={messagesEndRef} />
    </div>
  );
}
