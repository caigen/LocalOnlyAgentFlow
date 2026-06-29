import { useState } from 'react';
import Welcome from './components/Welcome';
import MachineInfo from './components/MachineInfo';
import EnhancedChat from './components/EnhancedChat';
import Chat from './components/Chat';
import { TaskManager } from './components/TaskManager';
import './App.css';

function App() {
  const [mode, setMode] = useState('welcome'); // 'welcome', 'machine', 'enhanced', 'standard', or 'tasks'

  const renderContent = () => {
    switch (mode) {
      case 'welcome':
        return <Welcome />;
      case 'machine':
        return <MachineInfo />;
      case 'enhanced':
        return <EnhancedChat />;
      case 'standard':
        return <Chat />;
      case 'tasks':
        return <TaskManager />;
      default:
        return <Welcome />;
    }
  };

  return (
    <div className="app">
      <div className="mode-switcher">
        <button
          className={`mode-button ${mode === 'welcome' ? 'active' : ''}`}
          onClick={() => setMode('welcome')}
        >
          Welcome
        </button>
        <button
          className={`mode-button ${mode === 'machine' ? 'active' : ''}`}
          onClick={() => setMode('machine')}
        >
          Machine Info
        </button>
        <button
          className={`mode-button ${mode === 'standard' ? 'active' : ''}`}
          onClick={() => setMode('standard')}
        >
          Standard Chat
        </button>
        <button
          className={`mode-button ${mode === 'enhanced' ? 'active' : ''}`}
          onClick={() => setMode('enhanced')}
        >
          Prompt Enhancement Flow
        </button>
        <button
          className={`mode-button ${mode === 'tasks' ? 'active' : ''}`}
          onClick={() => setMode('tasks')}
        >
          Task Manager
        </button>
      </div>
      {renderContent()}
    </div>
  );
}

export default App;
