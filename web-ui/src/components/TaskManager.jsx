import { useState, useEffect } from 'react';
import { api } from '../services/api';

export function TaskManager() {
  const [tasks, setTasks] = useState([]);
  const [templates, setTemplates] = useState([]);
  const [models, setModels] = useState([]);
  const [selectedTask, setSelectedTask] = useState(null);
  const [showCreateForm, setShowCreateForm] = useState(false);
  const [executions, setExecutions] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const [formData, setFormData] = useState({
    name: '',
    description: '',
    type: 'LLMChat',
    rawData: '',
    modelId: '',
    templateId: null,
    scheduledAt: '',
    recurrenceType: 'None',
    recurrenceInterval: 1,
    recurrenceTime: '09:00',
  });

  useEffect(() => {
    loadTasks();
    loadTemplates();
    loadModels();
  }, []);

  const loadTasks = async () => {
    try {
      const data = await api.getTasks(false);
      setTasks(data);
    } catch (err) {
      setError('Failed to load tasks: ' + err.message);
    }
  };

  const loadTemplates = async () => {
    try {
      const data = await api.getTemplates(false);
      setTemplates(data);
    } catch (err) {
      console.error('Failed to load templates:', err);
    }
  };

  const loadModels = async () => {
    try {
      const data = await api.getModels();
      setModels(data);
    } catch (err) {
      console.error('Failed to load models:', err);
    }
  };

  const handleCreateTask = async (e) => {
    e.preventDefault();
    setLoading(true);
    setError(null);

    try {
      const taskData = {
        name: formData.name,
        description: formData.description || null,
        type: formData.type,
        rawData: formData.rawData,
        modelId: formData.modelId || null,
        templateId: formData.templateId ? parseInt(formData.templateId) : null,
        scheduledAt: formData.scheduledAt || null,
        recurrence: formData.recurrenceType !== 'None' ? {
          type: formData.recurrenceType,
          intervalValue: parseInt(formData.recurrenceInterval),
          timeOfDay: formData.recurrenceTime ? parseTimeOfDay(formData.recurrenceTime) : null,
        } : null,
      };

      await api.createTask(taskData);
      await loadTasks();
      setShowCreateForm(false);
      resetForm();
    } catch (err) {
      setError('Failed to create task: ' + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleExecuteTask = async (taskId) => {
    setLoading(true);
    setError(null);

    try {
      await api.executeTask(taskId);
      await loadTasks();
      if (selectedTask?.id === taskId) {
        loadTaskExecutions(taskId);
      }
    } catch (err) {
      setError('Failed to execute task: ' + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleReplayTask = async (taskId) => {
    setLoading(true);
    setError(null);

    try {
      await api.replayTask(taskId);
      await loadTasks();
      if (selectedTask?.id === taskId) {
        loadTaskExecutions(taskId);
      }
    } catch (err) {
      setError('Failed to replay task: ' + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleCancelTask = async (taskId) => {
    try {
      await api.cancelTask(taskId);
      await loadTasks();
    } catch (err) {
      setError('Failed to cancel task: ' + err.message);
    }
  };

  const handleDeleteTask = async (taskId) => {
    if (!confirm('Are you sure you want to delete this task?')) {
      return;
    }

    try {
      await api.deleteTask(taskId);
      await loadTasks();
      if (selectedTask?.id === taskId) {
        setSelectedTask(null);
        setExecutions([]);
      }
    } catch (err) {
      setError('Failed to delete task: ' + err.message);
    }
  };

  const loadTaskExecutions = async (taskId) => {
    try {
      const data = await api.getTaskExecutions(taskId, 10);
      setExecutions(data);
    } catch (err) {
      console.error('Failed to load executions:', err);
    }
  };

  const selectTask = async (task) => {
    setSelectedTask(task);
    await loadTaskExecutions(task.id);
  };

  const resetForm = () => {
    setFormData({
      name: '',
      description: '',
      type: 'LLMChat',
      rawData: '',
      modelId: '',
      templateId: null,
      scheduledAt: '',
      recurrenceType: 'None',
      recurrenceInterval: 1,
      recurrenceTime: '09:00',
    });
  };

  const parseTimeOfDay = (timeString) => {
    const [hours, minutes] = timeString.split(':');
    return `${hours.padStart(2, '0')}:${minutes.padStart(2, '0')}:00`;
  };

  const formatDate = (dateString) => {
    if (!dateString) return 'N/A';
    return new Date(dateString).toLocaleString();
  };

  const getStatusColor = (status) => {
    const colors = {
      Pending: '#808080',
      Scheduled: '#4169E1',
      Running: '#FFD700',
      Completed: '#32CD32',
      Failed: '#DC143C',
      Cancelled: '#A9A9A9',
      Paused: '#FFA500',
    };
    return colors[status] || '#000000';
  };

  return (
    <div style={{ padding: '20px', fontFamily: 'Arial, sans-serif' }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '20px' }}>
        <h1>Task Manager</h1>
        <button
          onClick={() => setShowCreateForm(!showCreateForm)}
          style={{
            padding: '10px 20px',
            backgroundColor: '#4169E1',
            color: 'white',
            border: 'none',
            borderRadius: '4px',
            cursor: 'pointer',
          }}
        >
          {showCreateForm ? 'Cancel' : 'Create New Task'}
        </button>
      </div>

      {error && (
        <div style={{ padding: '10px', backgroundColor: '#ffebee', color: '#c62828', borderRadius: '4px', marginBottom: '20px' }}>
          {error}
        </div>
      )}

      {showCreateForm && (
        <div style={{ backgroundColor: '#f5f5f5', padding: '20px', borderRadius: '8px', marginBottom: '20px' }}>
          <h2>Create New Task</h2>
          <form onSubmit={handleCreateTask}>
            <div style={{ marginBottom: '15px' }}>
              <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>Name *</label>
              <input
                type="text"
                value={formData.name}
                onChange={(e) => setFormData({ ...formData, name: e.target.value })}
                required
                style={{ width: '100%', padding: '8px', borderRadius: '4px', border: '1px solid #ccc' }}
              />
            </div>

            <div style={{ marginBottom: '15px' }}>
              <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>Description</label>
              <textarea
                value={formData.description}
                onChange={(e) => setFormData({ ...formData, description: e.target.value })}
                style={{ width: '100%', padding: '8px', borderRadius: '4px', border: '1px solid #ccc', minHeight: '60px' }}
              />
            </div>

            <div style={{ marginBottom: '15px' }}>
              <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>Task Type</label>
              <select
                value={formData.type}
                onChange={(e) => setFormData({ ...formData, type: e.target.value })}
                style={{ width: '100%', padding: '8px', borderRadius: '4px', border: '1px solid #ccc' }}
              >
                <option value="LLMChat">LLM Chat</option>
                <option value="LLMCompletion">LLM Completion</option>
                <option value="Custom">Custom</option>
              </select>
            </div>

            <div style={{ marginBottom: '15px' }}>
              <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>Model</label>
              <select
                value={formData.modelId}
                onChange={(e) => setFormData({ ...formData, modelId: e.target.value })}
                style={{ width: '100%', padding: '8px', borderRadius: '4px', border: '1px solid #ccc' }}
              >
                <option value="">Select a model</option>
                {models.map((model) => (
                  <option key={model.id} value={model.id}>
                    {model.name}
                  </option>
                ))}
              </select>
            </div>

            <div style={{ marginBottom: '15px' }}>
              <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>Template (Optional)</label>
              <select
                value={formData.templateId || ''}
                onChange={(e) => setFormData({ ...formData, templateId: e.target.value || null })}
                style={{ width: '100%', padding: '8px', borderRadius: '4px', border: '1px solid #ccc' }}
              >
                <option value="">No template</option>
                {templates.map((template) => (
                  <option key={template.id} value={template.id}>
                    {template.name}
                  </option>
                ))}
              </select>
            </div>

            <div style={{ marginBottom: '15px' }}>
              <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>Task Input *</label>
              <textarea
                value={formData.rawData}
                onChange={(e) => setFormData({ ...formData, rawData: e.target.value })}
                required
                placeholder="Enter the task input (e.g., prompt for LLM)"
                style={{ width: '100%', padding: '8px', borderRadius: '4px', border: '1px solid #ccc', minHeight: '100px' }}
              />
            </div>

            <div style={{ marginBottom: '15px' }}>
              <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>Scheduled Time (Optional)</label>
              <input
                type="datetime-local"
                value={formData.scheduledAt}
                onChange={(e) => setFormData({ ...formData, scheduledAt: e.target.value })}
                style={{ width: '100%', padding: '8px', borderRadius: '4px', border: '1px solid #ccc' }}
              />
            </div>

            <div style={{ marginBottom: '15px' }}>
              <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>Recurrence</label>
              <select
                value={formData.recurrenceType}
                onChange={(e) => setFormData({ ...formData, recurrenceType: e.target.value })}
                style={{ width: '100%', padding: '8px', borderRadius: '4px', border: '1px solid #ccc' }}
              >
                <option value="None">No Recurrence</option>
                <option value="Hourly">Hourly</option>
                <option value="Daily">Daily</option>
                <option value="Weekly">Weekly</option>
                <option value="Monthly">Monthly</option>
              </select>
            </div>

            {formData.recurrenceType !== 'None' && (
              <>
                <div style={{ marginBottom: '15px' }}>
                  <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>Interval</label>
                  <input
                    type="number"
                    min="1"
                    value={formData.recurrenceInterval}
                    onChange={(e) => setFormData({ ...formData, recurrenceInterval: e.target.value })}
                    style={{ width: '100%', padding: '8px', borderRadius: '4px', border: '1px solid #ccc' }}
                  />
                </div>

                <div style={{ marginBottom: '15px' }}>
                  <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>Time of Day</label>
                  <input
                    type="time"
                    value={formData.recurrenceTime}
                    onChange={(e) => setFormData({ ...formData, recurrenceTime: e.target.value })}
                    style={{ width: '100%', padding: '8px', borderRadius: '4px', border: '1px solid #ccc' }}
                  />
                </div>
              </>
            )}

            <button
              type="submit"
              disabled={loading}
              style={{
                padding: '10px 20px',
                backgroundColor: loading ? '#ccc' : '#32CD32',
                color: 'white',
                border: 'none',
                borderRadius: '4px',
                cursor: loading ? 'not-allowed' : 'pointer',
              }}
            >
              {loading ? 'Creating...' : 'Create Task'}
            </button>
          </form>
        </div>
      )}

      <div style={{ display: 'grid', gridTemplateColumns: selectedTask ? '1fr 1fr' : '1fr', gap: '20px' }}>
        <div>
          <h2>Tasks</h2>
          <div style={{ display: 'flex', gap: '10px', marginBottom: '15px' }}>
            <button onClick={loadTasks} style={{ padding: '8px 16px', borderRadius: '4px', border: '1px solid #ccc', cursor: 'pointer' }}>
              Refresh
            </button>
          </div>

          {tasks.length === 0 ? (
            <p style={{ color: '#666' }}>No tasks found. Create one to get started!</p>
          ) : (
            <div style={{ display: 'flex', flexDirection: 'column', gap: '10px' }}>
              {tasks.map((task) => (
                <div
                  key={task.id}
                  onClick={() => selectTask(task)}
                  style={{
                    padding: '15px',
                    border: selectedTask?.id === task.id ? '2px solid #4169E1' : '1px solid #ddd',
                    borderRadius: '8px',
                    cursor: 'pointer',
                    backgroundColor: selectedTask?.id === task.id ? '#f0f8ff' : 'white',
                  }}
                >
                  <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'start' }}>
                    <div style={{ flex: 1 }}>
                      <h3 style={{ margin: '0 0 8px 0' }}>{task.name}</h3>
                      <div style={{ fontSize: '14px', color: '#666', marginBottom: '8px' }}>
                        {task.description || 'No description'}
                      </div>
                      <div style={{ display: 'flex', gap: '10px', flexWrap: 'wrap' }}>
                        <span
                          style={{
                            padding: '4px 8px',
                            borderRadius: '4px',
                            fontSize: '12px',
                            backgroundColor: getStatusColor(task.status),
                            color: 'white',
                          }}
                        >
                          {task.status}
                        </span>
                        <span style={{ fontSize: '12px', color: '#666' }}>Type: {task.type}</span>
                        {task.modelId && <span style={{ fontSize: '12px', color: '#666' }}>Model: {task.modelId}</span>}
                        {task.executionCount > 0 && (
                          <span style={{ fontSize: '12px', color: '#666' }}>Runs: {task.executionCount}</span>
                        )}
                      </div>
                      {task.scheduledAt && (
                        <div style={{ fontSize: '12px', color: '#666', marginTop: '8px' }}>
                          Scheduled: {formatDate(task.scheduledAt)}
                        </div>
                      )}
                    </div>
                    <div style={{ display: 'flex', gap: '5px' }}>
                      <button
                        onClick={(e) => {
                          e.stopPropagation();
                          handleExecuteTask(task.id);
                        }}
                        disabled={loading || task.status === 'Running'}
                        style={{
                          padding: '6px 12px',
                          fontSize: '12px',
                          borderRadius: '4px',
                          border: 'none',
                          backgroundColor: '#32CD32',
                          color: 'white',
                          cursor: loading || task.status === 'Running' ? 'not-allowed' : 'pointer',
                        }}
                      >
                        Execute
                      </button>
                      {(task.status === 'Completed' || task.status === 'Failed') && (
                        <button
                          onClick={(e) => {
                            e.stopPropagation();
                            handleReplayTask(task.id);
                          }}
                          disabled={loading}
                          style={{
                            padding: '6px 12px',
                            fontSize: '12px',
                            borderRadius: '4px',
                            border: 'none',
                            backgroundColor: '#4169E1',
                            color: 'white',
                            cursor: loading ? 'not-allowed' : 'pointer',
                          }}
                        >
                          Replay
                        </button>
                      )}
                      <button
                        onClick={(e) => {
                          e.stopPropagation();
                          handleDeleteTask(task.id);
                        }}
                        style={{
                          padding: '6px 12px',
                          fontSize: '12px',
                          borderRadius: '4px',
                          border: 'none',
                          backgroundColor: '#DC143C',
                          color: 'white',
                          cursor: 'pointer',
                        }}
                      >
                        Delete
                      </button>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>

        {selectedTask && (
          <div>
            <h2>Task Details</h2>
            <div style={{ backgroundColor: 'white', padding: '20px', borderRadius: '8px', border: '1px solid #ddd' }}>
              <h3>{selectedTask.name}</h3>
              <div style={{ marginBottom: '15px' }}>
                <strong>Status:</strong>{' '}
                <span style={{ color: getStatusColor(selectedTask.status) }}>{selectedTask.status}</span>
              </div>
              <div style={{ marginBottom: '15px' }}>
                <strong>Description:</strong> {selectedTask.description || 'N/A'}
              </div>
              <div style={{ marginBottom: '15px' }}>
                <strong>Type:</strong> {selectedTask.type}
              </div>
              <div style={{ marginBottom: '15px' }}>
                <strong>Model:</strong> {selectedTask.modelId || 'N/A'}
              </div>
              <div style={{ marginBottom: '15px' }}>
                <strong>Created:</strong> {formatDate(selectedTask.createdAt)}
              </div>
              {selectedTask.scheduledAt && (
                <div style={{ marginBottom: '15px' }}>
                  <strong>Scheduled:</strong> {formatDate(selectedTask.scheduledAt)}
                </div>
              )}
              {selectedTask.lastExecutedAt && (
                <div style={{ marginBottom: '15px' }}>
                  <strong>Last Executed:</strong> {formatDate(selectedTask.lastExecutedAt)}
                </div>
              )}
              <div style={{ marginBottom: '15px' }}>
                <strong>Execution Count:</strong> {selectedTask.executionCount}
              </div>
              {selectedTask.lastError && (
                <div style={{ marginBottom: '15px', color: '#DC143C' }}>
                  <strong>Last Error:</strong> {selectedTask.lastError}
                </div>
              )}

              <h3 style={{ marginTop: '20px' }}>Task Input</h3>
              <pre
                style={{
                  backgroundColor: '#f5f5f5',
                  padding: '10px',
                  borderRadius: '4px',
                  whiteSpace: 'pre-wrap',
                  wordBreak: 'break-word',
                }}
              >
                {selectedTask.rawData}
              </pre>

              {executions.length > 0 && (
                <>
                  <h3 style={{ marginTop: '20px' }}>Execution History</h3>
                  {executions.map((execution) => (
                    <div
                      key={execution.id}
                      style={{
                        marginBottom: '15px',
                        padding: '15px',
                        backgroundColor: '#f9f9f9',
                        borderRadius: '8px',
                        border: '1px solid #e0e0e0',
                      }}
                    >
                      <div style={{ marginBottom: '8px' }}>
                        <strong>Status:</strong>{' '}
                        <span style={{ color: getStatusColor(execution.status) }}>{execution.status}</span>
                      </div>
                      <div style={{ marginBottom: '8px', fontSize: '14px', color: '#666' }}>
                        <strong>Started:</strong> {formatDate(execution.startedAt)}
                      </div>
                      {execution.completedAt && (
                        <div style={{ marginBottom: '8px', fontSize: '14px', color: '#666' }}>
                          <strong>Completed:</strong> {formatDate(execution.completedAt)}
                        </div>
                      )}
                      {execution.durationMs && (
                        <div style={{ marginBottom: '8px', fontSize: '14px', color: '#666' }}>
                          <strong>Duration:</strong> {execution.durationMs}ms
                        </div>
                      )}
                      {execution.tokensGenerated && (
                        <div style={{ marginBottom: '8px', fontSize: '14px', color: '#666' }}>
                          <strong>Tokens:</strong> {execution.tokensGenerated}
                        </div>
                      )}
                      {execution.error && (
                        <div style={{ marginBottom: '8px', color: '#DC143C' }}>
                          <strong>Error:</strong> {execution.error}
                        </div>
                      )}
                      {execution.result && (
                        <>
                          <strong>Result:</strong>
                          <pre
                            style={{
                              backgroundColor: 'white',
                              padding: '10px',
                              borderRadius: '4px',
                              marginTop: '8px',
                              whiteSpace: 'pre-wrap',
                              wordBreak: 'break-word',
                              fontSize: '13px',
                            }}
                          >
                            {execution.result}
                          </pre>
                        </>
                      )}
                    </div>
                  ))}
                </>
              )}
            </div>
          </div>
        )}
      </div>
    </div>
  );
}
