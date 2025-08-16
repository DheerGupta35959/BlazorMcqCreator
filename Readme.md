# MCQ Creator - Blazor Application 🦜⛓️

![Blazor](https://img.shields.io/badge/Blazor-512BD4?style=for-the-badge&logo=blazor&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Ollama](https://img.shields.io/badge/Ollama-FF6B6B?style=for-the-badge&logo=llama&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)

A powerful Blazor Server application that automatically generates Multiple Choice Questions (MCQs) from uploaded documents using **Ollama** local LLM models. The application implements a sequential chain pattern to first generate questions and then provide expert review and analysis.

---

## 👨‍💻 Created By

**[Dheer Gupta](http://dheergupta.in/)**  
_Full Stack Developer & AI Enthusiast_

🌐 **Website**: [dheergupta.in](http://dheergupta.in/)  
🚀 **Passionate about**: Educational Technology, AI Integration, and Modern Web Development

---

## 🚀 Features

- **📄 Document Upload**: Support for PDF and TXT file formats with intelligent parsing
- **🤖 AI-Powered Generation**: Uses Ollama local LLM models for intelligent MCQ creation
- **⚙️ Customizable Parameters**:
  - Number of questions (3-50)
  - Quiz tone (simple, formal, engaging, etc.)
- **👨‍🎓 Expert Review**: Automatic complexity analysis and educational recommendations
- **⚡ Real-time Updates**: Blazor Server with interactive UI and live feedback
- **📱 Responsive Design**: Bootstrap-based mobile-friendly interface
- **✅ Form Validation**: Client-side validation with comprehensive error handling
- **🔒 Privacy First**: Uses local Ollama models - no data sent to external APIs

## 🛠️ Prerequisites

- **.NET 8.0 SDK** or later
- **Ollama** installed and running locally
- **LLM Model** downloaded in Ollama (e.g., `llama3.1`, `mistral`, `codellama`)
- **Visual Studio 2022** or **VS Code** (optional but recommended)

## 📦 Installation & Setup

### 1. Install Ollama

Download and install Ollama from [ollama.ai](https://ollama.ai/)

```bash
# Download a model (choose one or more)
ollama pull llama3.1
ollama pull mistral
ollama pull codellama
```

### 2. Clone and Setup Project

```bash
# Clone the repository
git clone <your-repo-url>
cd McqCreator

# Restore dependencies
dotnet restore

# Install required NuGet package
dotnet add package itext7
```

### 3. Configure Application

Update `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "Ollama": {
    "BaseUrl": "http://localhost:11434",
    "DefaultModel": "llama3.1"
  }
}
```

### 4. Run the Application

```bash
# Start Ollama (if not running as service)
ollama serve

# In another terminal, start the Blazor app
dotnet run
```

Access the application at: `https://localhost:5001` or `http://localhost:5000`

## ⚙️ Configuration Options

### Ollama Configuration

| Setting               | Description       | Default                  |
| --------------------- | ----------------- | ------------------------ |
| `Ollama:BaseUrl`      | Ollama server URL | `http://localhost:11434` |
| `Ollama:DefaultModel` | Default LLM model | `llama3.1`               |

### File Upload Limits

Modify in `Program.cs`:

```csharp
builder.Services.Configure<IISServerOptions>(options =>
{
    options.MaxRequestBodySize = 20 * 1024 * 1024; // 20MB
});
```

## 📋 How to Use

1. **📂 Upload Document**:

   - Click "Upload a PDF or TXT file"
   - Select your educational content file
   - Supported formats: `.pdf`, `.txt`

2. **🎯 Configure Parameters**:

   - **MCQ Count**: Choose 3-50 questions
   - **Quiz Tone**: Enter desired style (e.g., "simple", "formal", "engaging")

3. **🚀 Generate Questions**:

   - Click "Create MCQs"
   - Wait for AI processing (may take 30-60 seconds)
   - Review generated questions and expert analysis

4. **📊 Review Results**:
   - View questions in organized table format
   - Read expert complexity analysis
   - Questions include multiple choice options and correct answers

## 🤖 Supported LLM Models

The application works with any Ollama-compatible model. Recommended models:

| Model       | Size  | Best For               | Performance |
| ----------- | ----- | ---------------------- | ----------- |
| `llama3.1`  | 4.7GB | General MCQ generation | ⭐⭐⭐⭐⭐  |
| `mistral`   | 4.1GB | Educational content    | ⭐⭐⭐⭐    |
| `codellama` | 3.8GB | Technical subjects     | ⭐⭐⭐⭐    |
| `phi3`      | 2.3GB | Lightweight, fast      | ⭐⭐⭐      |

## 🔧 Technical Implementation

### Sequential Processing Chain

1. **Document Parsing**: Extract text from uploaded files using iText7 (PDF) or StreamReader (TXT)
2. **MCQ Generation**: Send structured prompt to Ollama model for question creation
3. **Expert Review**: Analyze generated questions for grade-level appropriateness
4. **Data Processing**: Parse JSON response and format for table display

### API Integration

```csharp
// Ollama API endpoint structure
POST http://localhost:11434/api/generate
{
    "model": "llama3.1",
    "prompt": "Your structured prompt here...",
    "stream": false
}
```

## 🛡️ Error Handling & Validation

- **File Format Validation**: Only PDF and TXT files accepted
- **File Size Limits**: Configurable upload size restrictions
- **Model Availability**: Automatic fallback to default model
- **Network Error Handling**: Graceful handling of Ollama connection issues
- **Input Sanitization**: Server-side validation for all user inputs

## 🎨 UI/UX Features

- **Modern Bootstrap 5 Design**: Professional, responsive interface
- **Real-time Form Validation**: Instant feedback on user input
- **Loading States**: Visual indicators during AI processing
- **Responsive Tables**: Mobile-optimized MCQ display
- **Error Messages**: User-friendly error notifications
- **Progress Indicators**: Clear status updates during processing

## 🚀 Deployment Options

### Local Development

```bash
# Ensure Ollama is running
ollama serve

# Start the application
dotnet run
```

### Production Considerations

- Ensure Ollama is accessible from your deployment environment
- Configure appropriate model for your hardware capabilities
- Set up proper logging and monitoring
- Consider load balancing for multiple users

## 🔒 Privacy & Security

- **Local Processing**: All AI processing happens locally via Ollama
- **No External APIs**: No data sent to third-party services
- **Secure File Handling**: Files processed in memory and not stored
- **Input Validation**: Comprehensive server-side validation
- **Error Sanitization**: Safe error message display without exposing internals

## 🧪 Testing

### Manual Testing Checklist

- [ ] Ollama service connectivity
- [ ] PDF file upload and text extraction
- [ ] TXT file upload and processing
- [ ] MCQ generation with various models
- [ ] Form validation (all input fields)
- [ ] Error handling for large files
- [ ] Responsive design across devices
- [ ] Expert review generation

### Performance Testing

```bash
# Test Ollama connectivity
curl http://localhost:11434/api/tags

# Test model availability
curl http://localhost:11434/api/show -d '{"name": "llama3.1"}'
```

## 🆘 Troubleshooting

### Common Issues

**Problem**: "Connection to Ollama failed"  
**Solution**:

- Ensure Ollama is running: `ollama serve`
- Check if the service is accessible: `curl http://localhost:11434/api/tags`
- Verify the BaseUrl in `appsettings.json`

**Problem**: "Model not found"  
**Solution**:

- List available models: `ollama list`
- Pull required model: `ollama pull llama3.1`
- Update DefaultModel in configuration

**Problem**: Slow MCQ generation  
**Solution**:

- Use smaller models for faster response (e.g., `phi3`)
- Reduce number of MCQs requested
- Consider upgrading hardware (more RAM/CPU)

**Problem**: PDF text extraction fails  
**Solution**:

- Ensure PDF contains selectable text (not scanned images)
- Try converting scanned PDFs to text-searchable format
- Check file size is within limits

## 🔮 Future Enhancements

- [ ] **Multi-Model Support**: Allow users to select different Ollama models
- [ ] **Question Bank**: Save and manage generated questions
- [ ] **Export Options**: PDF, Word, and Excel export functionality
- [ ] **Batch Processing**: Upload multiple files simultaneously
- [ ] **Custom Prompts**: Allow users to customize generation prompts
- [ ] **Question Categories**: Organize questions by topics/subjects
- [ ] **Difficulty Scoring**: AI-powered difficulty assessment
- [ ] **Integration APIs**: REST API for external system integration

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/ollama-enhancement`)
3. Commit your changes (`git commit -m 'Add Ollama model selection'`)
4. Push to the branch (`git push origin feature/ollama-enhancement`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- **Ollama Team** for providing excellent local LLM infrastructure
- **iText** for robust PDF processing capabilities
- **Microsoft** for the Blazor framework
- **Bootstrap Team** for the responsive UI framework

---

**🔥 Built with passion by [Dheer Gupta](http://dheergupta.in/) | Empowering Education through AI Innovation**

_If you find this project helpful, please consider giving it a ⭐ on GitHub!_
