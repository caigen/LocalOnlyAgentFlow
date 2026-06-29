const API_BASE_URL = '';  // Using proxy from vite.config.js

export const api = {
  // Health check
  async checkHealth() {
    const response = await fetch(`${API_BASE_URL}/health`);
    return response.json();
  },

  // Model management
  async getModels() {
    const response = await fetch(`${API_BASE_URL}/v1/models`);
    return response.json();
  },

  async getBuiltInModels() {
    const response = await fetch(`${API_BASE_URL}/v1/models/builtin`);
    return response.json();
  },

  async getModel(modelId) {
    const response = await fetch(`${API_BASE_URL}/v1/models/${modelId}`);
    return response.json();
  },

  async loadModel(modelId) {
    const response = await fetch(`${API_BASE_URL}/v1/models/${modelId}/load`, {
      method: 'POST',
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.detail || error.error || 'Failed to load model');
    }

    return response.json();
  },

  async downloadModel(modelId) {
    const response = await fetch(`${API_BASE_URL}/v1/models/${modelId}/download`, {
      method: 'POST',
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.detail || error.error || 'Failed to download model');
    }

    return response.json();
  },

  async getModelStatus(modelId) {
    const response = await fetch(`${API_BASE_URL}/v1/models/${modelId}/status`);
    return response.json();
  },

  // Prompt Enhancement
  async enhancePrompt(rawPrompt, enhancerModelId, reviewerModelId, enableReview = true, options = {}) {
    const params = new URLSearchParams({
      enhancerModelId,
      enableReview: enableReview.toString(),
    });

    if (enableReview && reviewerModelId) {
      params.append('reviewerModelId', reviewerModelId);
    }

    const response = await fetch(`${API_BASE_URL}/v1/prompt/enhance?${params}`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({
        rawPrompt,
        maxTokens: options.maxTokens || 2048,
        temperature: options.temperature || 0.7,
        topP: options.topP || 0.9,
      }),
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.detail || error.error || 'Failed to enhance prompt');
    }

    return response.json();
  },

  // Chat
  async sendChatMessage(modelId, messages, options = {}) {
    const response = await fetch(`${API_BASE_URL}/v1/chat/completions`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({
        modelId,
        messages,
        maxTokens: options.maxTokens || 4096,
        temperature: options.temperature || 0.7,
        topP: options.topP || 0.9,
        stop: options.stop || [],
      }),
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.detail || 'Failed to send message');
    }

    return response.json();
  },

  // Text completion
  async complete(prompt, options = {}) {
    const response = await fetch(`${API_BASE_URL}/v1/completions`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({
        prompt,
        maxTokens: options.maxTokens || 4096,
        temperature: options.temperature || 0.7,
        topP: options.topP || 0.9,
        stop: options.stop || [],
      }),
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.detail || 'Failed to complete');
    }

    return response.json();
  },

  // Machine Capabilities
  async getMachineCapabilities() {
    const response = await fetch(`${API_BASE_URL}/v1/machine/capabilities`);
    return response.json();
  },

  async getModelCompatibility(modelId) {
    const response = await fetch(`${API_BASE_URL}/v1/machine/compatibility/${modelId}`);
    return response.json();
  },

  async getAllModelsCompatibility() {
    const response = await fetch(`${API_BASE_URL}/v1/machine/compatibility`);
    return response.json();
  },

  async getCompatibleModels() {
    const response = await fetch(`${API_BASE_URL}/v1/models/compatible`);
    return response.json();
  },

  // Task Management
  async getTasks(includeInactive = false) {
    const params = new URLSearchParams({ includeInactive: includeInactive.toString() });
    const response = await fetch(`${API_BASE_URL}/v1/tasks?${params}`);
    return response.json();
  },

  async getTask(id) {
    const response = await fetch(`${API_BASE_URL}/v1/tasks/${id}`);
    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.error || 'Failed to get task');
    }
    return response.json();
  },

  async getTasksByStatus(status) {
    const response = await fetch(`${API_BASE_URL}/v1/tasks/status/${status}`);
    return response.json();
  },

  async createTask(taskData) {
    const response = await fetch(`${API_BASE_URL}/v1/tasks`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(taskData),
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.detail || error.error || 'Failed to create task');
    }

    return response.json();
  },

  async updateTask(id, taskData) {
    const response = await fetch(`${API_BASE_URL}/v1/tasks/${id}`, {
      method: 'PUT',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(taskData),
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.detail || error.error || 'Failed to update task');
    }

    return response.json();
  },

  async deleteTask(id) {
    const response = await fetch(`${API_BASE_URL}/v1/tasks/${id}`, {
      method: 'DELETE',
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.detail || error.error || 'Failed to delete task');
    }

    return response.json();
  },

  async executeTask(id) {
    const response = await fetch(`${API_BASE_URL}/v1/tasks/${id}/execute`, {
      method: 'POST',
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.detail || error.error || 'Failed to execute task');
    }

    return response.json();
  },

  async replayTask(id) {
    const response = await fetch(`${API_BASE_URL}/v1/tasks/${id}/replay`, {
      method: 'POST',
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.detail || error.error || 'Failed to replay task');
    }

    return response.json();
  },

  async cancelTask(id) {
    const response = await fetch(`${API_BASE_URL}/v1/tasks/${id}/cancel`, {
      method: 'POST',
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.detail || error.error || 'Failed to cancel task');
    }

    return response.json();
  },

  async pauseTask(id) {
    const response = await fetch(`${API_BASE_URL}/v1/tasks/${id}/pause`, {
      method: 'POST',
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.detail || error.error || 'Failed to pause task');
    }

    return response.json();
  },

  async resumeTask(id) {
    const response = await fetch(`${API_BASE_URL}/v1/tasks/${id}/resume`, {
      method: 'POST',
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.detail || error.error || 'Failed to resume task');
    }

    return response.json();
  },

  async getTaskExecutions(id, limit = 10) {
    const params = new URLSearchParams({ limit: limit.toString() });
    const response = await fetch(`${API_BASE_URL}/v1/tasks/${id}/executions?${params}`);
    return response.json();
  },

  // Template Management
  async getTemplates(includeInactive = false) {
    const params = new URLSearchParams({ includeInactive: includeInactive.toString() });
    const response = await fetch(`${API_BASE_URL}/v1/templates?${params}`);
    return response.json();
  },

  async getTemplate(id) {
    const response = await fetch(`${API_BASE_URL}/v1/templates/${id}`);
    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.error || 'Failed to get template');
    }
    return response.json();
  },

  async createTemplate(templateData) {
    const response = await fetch(`${API_BASE_URL}/v1/templates`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(templateData),
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.detail || error.error || 'Failed to create template');
    }

    return response.json();
  },

  async updateTemplate(id, templateData) {
    const response = await fetch(`${API_BASE_URL}/v1/templates/${id}`, {
      method: 'PUT',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(templateData),
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.detail || error.error || 'Failed to update template');
    }

    return response.json();
  },

  async deleteTemplate(id) {
    const response = await fetch(`${API_BASE_URL}/v1/templates/${id}`, {
      method: 'DELETE',
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.detail || error.error || 'Failed to delete template');
    }

    return response.json();
  },
};
