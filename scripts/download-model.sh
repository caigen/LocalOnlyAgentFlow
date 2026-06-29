#!/bin/bash

# Bash script to download GGUF models from Hugging Face

set -e

# Default output directory
OUTPUT_DIR="models"

# Function to display usage
usage() {
    echo "Usage: $0 <model>"
    echo "Available models:"
    echo "  tinyllama  - TinyLlama 1.1B (smallest, fastest)"
    echo "  qwen       - Qwen2.5 0.5B (very small)"
    echo "  phi3       - Phi-3 Mini 4K (larger, more capable)"
    exit 1
}

# Check if model parameter is provided
if [ $# -eq 0 ]; then
    usage
fi

MODEL=$1

# Create models directory if it doesn't exist
mkdir -p "$OUTPUT_DIR"

# Model URLs (using smaller quantized versions for faster downloads)
case $MODEL in
    tinyllama)
        MODEL_NAME="tinyllama-1.1b-chat-v1.0.Q4_K_M.gguf"
        MODEL_URL="https://huggingface.co/TheBloke/TinyLlama-1.1B-Chat-v1.0-GGUF/resolve/main/tinyllama-1.1b-chat-v1.0.Q4_K_M.gguf"
        ;;
    qwen)
        MODEL_NAME="qwen2.5-0.5b-instruct-q4_k_m.gguf"
        MODEL_URL="https://huggingface.co/Qwen/Qwen2.5-0.5B-Instruct-GGUF/resolve/main/qwen2.5-0.5b-instruct-q4_k_m.gguf"
        ;;
    phi3)
        MODEL_NAME="Phi-3-mini-4k-instruct-q4.gguf"
        MODEL_URL="https://huggingface.co/microsoft/Phi-3-mini-4k-instruct-gguf/resolve/main/Phi-3-mini-4k-instruct-q4.gguf"
        ;;
    *)
        echo "Error: Unknown model '$MODEL'"
        usage
        ;;
esac

OUTPUT_PATH="$OUTPUT_DIR/$MODEL_NAME"

echo ""
echo "Downloading $MODEL_NAME..."
echo "URL: $MODEL_URL"
echo "Output: $OUTPUT_PATH"
echo ""

# Download the file using curl or wget
if command -v curl &> /dev/null; then
    curl -L -o "$OUTPUT_PATH" "$MODEL_URL"
elif command -v wget &> /dev/null; then
    wget -O "$OUTPUT_PATH" "$MODEL_URL"
else
    echo "Error: Neither curl nor wget is available. Please install one of them."
    exit 1
fi

echo ""
echo "Download completed successfully!"
echo ""
echo "To use this model, update your appsettings.json:"
echo ""
echo "{"
echo "  \"LLM\": {"
echo "    \"ModelPath\": \"$OUTPUT_PATH\","
echo "    ..."
echo "  }"
echo "}"
echo ""
