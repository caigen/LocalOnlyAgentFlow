# Local Only Agent Flow - Web UI

React-based web interface for chatting with locally-hosted LLM models.

## Features

- 🎨 Modern, clean chat interface
- 🤖 Model selection and management
- 💬 Real-time chat with markdown support
- 📱 Responsive design (mobile-friendly)
- 🚀 Built with React + Vite for fast performance
- 🔒 100% local - all processing on your machine

## Prerequisites

- Node.js 18+ and npm
- Backend API server running (see main README.md)

## Quick Start

### 1. Install Dependencies

```bash
cd web-ui
npm install
```

### 2. Start Backend API

In a separate terminal, start the backend API server:

```bash
cd ..
dotnet run --project src/LocalOnlyAgentFlow.API
```

### 3. Start Development Server

```bash
npm run dev
```

The web UI will be available at: http://localhost:3000

## Usage

1. **Select a Model**: Choose from pre-installed models in the dropdown
2. **Load Model**: Click "Load Model" button
3. **Start Chatting**: Type your message and press Enter

## Build for Production

```bash
npm run build
```

The production build will be in the `dist/` directory.

To preview the production build:

```bash
npm run preview
```

## Development

### Project Structure

```
web-ui/
├── src/
│   ├── components/       # React components
│   │   ├── Chat.jsx      # Main chat container
│   │   ├── MessageList.jsx   # Message display
│   │   ├── MessageInput.jsx  # User input
│   │   └── ModelSelector.jsx # Model management
│   ├── services/         # API integration
│   │   └── api.js        # Backend API calls
│   ├── App.jsx           # Root component
│   ├── main.jsx          # Entry point
│   └── index.css         # Global styles
├── public/               # Static assets
├── index.html            # HTML template
├── vite.config.js        # Vite configuration
└── package.json          # Dependencies
```

### Available Scripts

- `npm run dev` - Start development server (http://localhost:3000)
- `npm run build` - Build for production
- `npm run preview` - Preview production build
- `npm run lint` - Run ESLint

### API Proxy

The development server proxies API requests to `http://localhost:5000` (configured in `vite.config.js`).

## Features

### Chat Interface
- Markdown rendering for formatted responses
- Typing indicators while model is generating
- Smooth scrolling to new messages
- Clear chat history

### Model Management
- View all available models
- See which models are pre-installed
- Load models on demand
- Download additional models if needed

### Responsive Design
- Desktop: Full-width chat interface
- Tablet: Adapted layout
- Mobile: Optimized for small screens

## Tech Stack

- **React 18** - UI framework
- **Vite 5** - Build tool and dev server
- **react-markdown** - Markdown rendering
- **CSS3** - Styling with CSS variables

## Configuration

### API URL

By default, the UI connects to `http://localhost:5000`. To change this, edit `vite.config.js`:

```js
server: {
  proxy: {
    '/v1': {
      target: 'http://your-api-url:port',
      changeOrigin: true,
    }
  }
}
```

### Port

To change the development server port, edit `vite.config.js`:

```js
server: {
  port: 3000,  // Change this
  // ...
}
```

## Troubleshooting

### Can't connect to API
- Ensure the backend API is running on port 5000
- Check that CORS is enabled in the API
- Verify the proxy configuration in `vite.config.js`

### Models not loading
- Check the API is running and accessible
- Open browser developer tools and check for errors
- Verify models are available at `/v1/models` endpoint

### Build fails
- Delete `node_modules/` and `package-lock.json`
- Run `npm install` again
- Ensure you're using Node.js 18 or higher

## Contributing

Contributions are welcome! Please follow the existing code style and component structure.

## License

Part of the Local Only Agent Flow project.
