# E2E Testing Guide - Prompt Enhancement Feature

## Overview

This guide walks you through testing the complete prompt enhancement feature from end to end.

## Architecture Summary

The implementation includes:

### Backend Components
- **PromptEnhancer** - Analyzes and enhances user prompts using a tiny LLM
- **PromptReviewer** - Reviews and refines enhanced prompts using a different tiny LLM
- **PromptEnhancementService** - Orchestrates the enhancement flow
- **API Endpoint** - `/v1/prompt/enhance` for processing prompts

### Frontend Components
- **EnhancedModelSelector** - UI for selecting enhancer, reviewer, and chat models
- **SplitView** - Side-by-side comparison of baseline vs enhanced flows
- **EnhancedChat** - Main chat interface with enhancement capabilities
- **Mode Switcher** - Toggle between standard and enhanced chat modes

## Prerequisites

1. .NET 10.0 SDK installed
2. Node.js installed (for frontend development)
3. At least 3 GB of free disk space for models

## Step-by-Step Testing

### Step 1: Start the Backend Server

```bash
cd c:\work\LocalOnlyAgentFlow\src\LocalOnlyAgentFlow.API
dotnet run
```

Expected output:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
```

### Step 2: Access the Application

Open your browser and navigate to:
```
http://localhost:5000
```

You should see the application with a mode switcher at the top showing:
- **Standard Chat** (original flow)
- **Enhanced Chat** (new prompt enhancement flow)

### Step 3: Select Enhanced Chat Mode

Click the **Enhanced Chat** button to activate the prompt enhancement feature.

### Step 4: Configure Models

You'll see the Enhanced Model Selector with three sections:

#### Section 1: Prompt Enhancer Model
- Select a tiny model (recommended: **Qwen2.5 0.5B Instruct Q4** - fastest)
- This model identifies intention and enhances your prompt

#### Section 2: Enable Review Toggle
- Keep the checkbox checked for best results
- This enables a second model to review the enhancement

#### Section 3: Prompt Reviewer Model
- Select a different tiny model (recommended: **TinyLlama 1.1B Chat Q4**)
- This model reviews and refines the enhanced prompt

#### Section 4: Chat Models
- Select one or more regular models for final chat responses
- Recommended: **Phi-3 Mini 4K Q4** or **Gemma2 2B Instruct Q4**

### Step 5: Download Models (if needed)

If any selected models show "📥 X.X GB to download":
1. Click **Download X Model(s)** button
2. Wait for downloads to complete (progress shown in real-time)
3. Models are cached for future use

### Step 6: Load Models

Once all models are downloaded:
1. Click **Start Enhanced Chat** button
2. Wait for all models to load into memory
3. You'll see a summary of loaded models

Expected loading time:
- Tiny models (0.5B-1B): 5-10 seconds
- Regular models (2B-4B): 15-30 seconds

### Step 7: Send a Test Prompt

Try a deliberately vague prompt to see the enhancement in action:

Example 1 - Vague request:
```
write code for login
```

Example 2 - Ambiguous request:
```
make it faster
```

Example 3 - Unclear context:
```
add error handling
```

### Step 8: Observe the Split View

After sending a message, you'll see two panels:

#### Left Panel: Baseline Flow
1. **Raw Prompt** - Your original message
2. **↓**
3. **Chat Results** - Direct responses from chat models

#### Right Panel: Enhanced Flow
1. **Raw Prompt** - Your original message
2. **↓** (via enhancer model)
3. **Enhanced Prompt** - Improved version with:
   - Identified Intention
   - Identified Purpose
4. **↓** (via reviewer model)
5. **Reviewed Prompt** - Final refined version with:
   - Review Comments
6. **↓**
7. **Chat Results** - Responses based on enhanced prompt

### Step 9: Compare Results

Look for improvements in the enhanced flow:
- More specific and detailed responses
- Better context understanding
- More relevant code examples
- Clearer explanations

### Step 10: View Enhancement Details

Toggle **Show/Hide Enhancement Details** to see:
- Model names used for each step
- Token counts for enhancement and review
- Total processing time
- Intention and purpose analysis
- Review comments

## Test Scenarios

### Test Case 1: Vague Programming Request

**Input:** "write login code"

**Expected Enhancement:**
- Intention: "User wants to implement authentication"
- Enhanced: "Write a complete login implementation with proper authentication, including username/password validation, session management, and security best practices"

**Expected Difference:**
- Baseline: Generic login code snippet
- Enhanced: Comprehensive login system with security considerations

### Test Case 2: Ambiguous Optimization

**Input:** "make it faster"

**Expected Enhancement:**
- Intention: "User wants to optimize code performance"
- Enhanced: "Optimize the code for better performance by identifying bottlenecks, reducing time complexity, and implementing efficient algorithms"

**Expected Difference:**
- Baseline: Confusion or generic speed tips
- Enhanced: Specific optimization strategies

### Test Case 3: Missing Context

**Input:** "add error handling"

**Expected Enhancement:**
- Intention: "User wants to add error handling to code"
- Enhanced: "Add comprehensive error handling including try-catch blocks, input validation, and graceful error recovery with appropriate user feedback"

**Expected Difference:**
- Baseline: Basic try-catch example
- Enhanced: Complete error handling strategy

### Test Case 4: Complex Request

**Input:** "create API endpoint"

**Expected Enhancement:**
- Intention: "User wants to create a REST API endpoint"
- Enhanced: "Create a RESTful API endpoint with proper HTTP methods, request/response handling, validation, error responses, and documentation"

**Expected Difference:**
- Baseline: Simple endpoint code
- Enhanced: Production-ready endpoint with best practices

## Performance Expectations

### Enhancement Phase
- Enhancer model processing: 500-2000ms (tiny model)
- Reviewer model processing: 500-2000ms (tiny model)
- Total enhancement overhead: 1-4 seconds

### Chat Phase
- Runs in parallel for both baseline and enhanced
- Same performance as standard chat mode

### Total Flow
- First message: 5-10 seconds (including enhancement)
- Subsequent messages: Similar timing

## Troubleshooting

### Issue: Models Not Loading

**Symptoms:** Error message "Failed to load models"

**Solutions:**
1. Check models are fully downloaded
2. Ensure sufficient RAM (at least 4GB free)
3. Try loading fewer models
4. Restart the backend server

### Issue: Enhancement Returns Same Prompt

**Symptoms:** Enhanced prompt identical to raw prompt

**Solutions:**
1. Check enhancer model is loaded correctly
2. Try a different tiny model
3. Increase temperature in `PromptEnhancementRequest` (backend)
4. Use a less vague input prompt

### Issue: Review Comments Say "Could not parse"

**Symptoms:** Review process fails gracefully

**Solutions:**
1. This is expected behavior - falls back to enhanced prompt
2. Try a different reviewer model
3. Check reviewer model is different from enhancer

### Issue: Split View Not Showing

**Symptoms:** No comparison visible

**Solutions:**
1. Check browser console for errors
2. Verify frontend built correctly: `npm run build`
3. Clear browser cache and reload
4. Check network tab for failed API calls

### Issue: Long Processing Time

**Symptoms:** Takes more than 15 seconds

**Solutions:**
1. Use smaller models (0.5B-1B parameters)
2. Reduce `maxTokens` in enhancement request
3. Check CPU usage - other processes may be competing
4. Consider using GPU acceleration (modify `GpuLayerCount` in config)

## API Testing (Alternative to UI)

You can also test the backend directly using curl:

### Test Enhancement Endpoint

```bash
# Load enhancer model
curl -X POST "http://localhost:5000/v1/models/qwen2.5-0.5b-instruct-q4/load"

# Load reviewer model
curl -X POST "http://localhost:5000/v1/models/tinyllama-1.1b-chat-q4/load"

# Test enhancement
curl -X POST "http://localhost:5000/v1/prompt/enhance?enhancerModelId=qwen2.5-0.5b-instruct-q4&reviewerModelId=tinyllama-1.1b-chat-q4&enableReview=true" \
  -H "Content-Type: application/json" \
  -d '{
    "rawPrompt": "write login code",
    "maxTokens": 1024,
    "temperature": 0.7,
    "topP": 0.9
  }'
```

Expected response:
```json
{
  "rawPrompt": "write login code",
  "enhancedPrompt": "Write a complete login implementation...",
  "reviewedPrompt": "Write a complete, secure login implementation...",
  "identifiedIntention": "User wants to implement authentication",
  "identifiedPurpose": "Create a secure login system",
  "reviewComments": "Enhancement is accurate and comprehensive",
  "makesSense": true,
  "refinementNeeded": false,
  "enhancementTokens": 234,
  "reviewTokens": 156,
  "totalProcessingTimeMs": 1250
}
```

## Verification Checklist

- [ ] Backend starts without errors
- [ ] Frontend loads at http://localhost:5000
- [ ] Mode switcher shows Standard and Enhanced options
- [ ] Enhanced mode shows model selection UI
- [ ] Can select enhancer, reviewer, and chat models
- [ ] Models download successfully
- [ ] Models load into memory
- [ ] Can send a message
- [ ] Split view appears after sending message
- [ ] Baseline flow shows direct chat results
- [ ] Enhanced flow shows enhancement steps
- [ ] Enhanced prompt differs from raw prompt
- [ ] Reviewed prompt shows review comments
- [ ] Chat results differ between baseline and enhanced
- [ ] Performance stats display correctly
- [ ] Can toggle enhancement details
- [ ] "New Chat" button resets the view
- [ ] Can switch back to Standard mode

## Success Criteria

✅ **Feature is working correctly if:**
1. Enhancement makes vague prompts more specific
2. Review validates and refines enhancements
3. Enhanced flow produces better chat responses
4. UI clearly shows the transformation at each step
5. Processing completes in under 10 seconds
6. No errors in console or logs

## Next Steps

After successful testing:
1. Experiment with different model combinations
2. Try various prompt types (code, explanations, creative writing)
3. Compare quality across different chat models
4. Adjust temperature/topP for different enhancement styles
5. Consider adding caching for frequently enhanced prompts

## Support

If you encounter issues:
1. Check backend logs: `dotnet run` console output
2. Check browser console: F12 Developer Tools
3. Review API responses: Network tab in DevTools
4. Verify model states: `GET /v1/models` endpoint
5. Check health: `GET /health` endpoint

---

**Congratulations!** You've successfully implemented and tested the prompt enhancement feature end-to-end. The system now intelligently enhances user prompts before sending them to chat models, resulting in better, more contextual responses.
