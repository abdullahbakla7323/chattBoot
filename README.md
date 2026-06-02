# Optimus — Desktop AI Assistant

Optimus is a native, cross-platform desktop AI assistant built entirely in **C# (.NET 10)** using **Avalonia UI** for high-performance rendering. It integrates the **Groq API** utilizing the lightning-fast **Llama 3.1** model to deliver a premium, responsive, and secure desktop chat experience.

Designed as an Object-Oriented Programming (OOP) school project showcase, Optimus integrates state-of-the-art software patterns, thread-safe asynchronous operations, and dynamic UI state management.

---

## 🌟 Key Features

* **Widescreen Premium UI:** A modern Slate-colored (`#090d16` & `#111827`) layout featuring a responsive Left Sidebar and Right Chat Area.
* **AI-Powered Topic Summarization:** When you start a new conversation, Optimus automatically triggers a non-blocking background task that uses the Llama model to summarize your first message into an elegant 2-3 word conversation title in the sidebar (e.g., *"teach me agent system"* -> *"AI Agent Systems"*).
* **Multi-Chat In-Memory Manager:** Completely functional, ChatGPT-like conversation switching. You can switch between active chats, and the entire message history is restored instantly.
* **Selectable Message Bubbles:** Sleek Emerald Green (User) and Deep Royal Blue (Optimus) message bubbles. Metinler can be easily selected and copied (`SelectableTextBlock`).
* **Background Loading & Progress Indicators:** An elegant, thin indeterminate `ProgressBar` is triggered during API requests.
* **Interactive Error Overlay Modal:** If the API key is missing or internet connectivity is lost, a modern blur overlay error modal is presented, preventing application crashes.
* **100% C# OOP Clean Architecture:** Demonstrates clear separation of concerns using Models, Services, Interfaces, asynchronous task pipelines (`async/await`), and thread-safe UI scheduling (`Dispatcher.UIThread`).

---

## 📂 Project Structure

```
optimus/
├── optimus.csproj          # .NET 10 project file defining dependencies
├── App.axaml               # Global application styling (forced modern Dark mode)
├── App.axaml.cs            # Entry point lifecycle management
├── Program.cs              # Avalonia application builder entry point
├── appsettings.json        # API configuration settings (Groq API Key)
│
├── Models/
│   ├── Message.cs          # Message data model (Content, Sender, Timestamp)
│   └── Conversation.cs     # Conversation state model (Id, Title, Message list)
│
├── Services/
│   ├── ConfigService.cs    # Reads and parses appsettings.json dynamically at runtime
│   ├── ILanguageDetector.cs# Interface for language classifier
│   ├── LanguageDetector.cs # Algorithm to classify Turkish vs. English texts
│   ├── IChatService.cs     # Interface for the Groq API handler
│   └── GroqChatService.cs  # Asynchronous Groq HTTP integration and AI summarizer
│
└── MainWindow.axaml        # Core widescreen desktop UI layout (XAML)
└── MainWindow.axaml.cs     # Code-behind managing UI rendering, background Tasks, and switching
```

---

## 🛠️ Prerequisites

* **.NET 10.0 SDK** (Installed natively on macOS / Windows)
* A **Groq API Key** (Free registration at [console.groq.com](https://console.groq.com/))

---

## ⚙️ Configuration

Open `appsettings.json` located in the root of the project folder and paste your Groq API Key into the `ApiKey` field:

```json
{
  "Groq": {
    "ApiKey": "YOUR_GROQ_API_KEY",
    "Model": "llama-3.1-8b-instant",
    "BaseUrl": "https://api.groq.com/openai/v1/chat/completions"
  }
}
```

---

## 🚀 How to Build and Run

### 1. Navigate to the project directory:
```bash
cd /Users/abdullahbakla/Desktop/optimus
```

### 2. Build the project to verify compilation:
```bash
dotnet build
```

### 3. Run the application:
```bash
dotnet run
```

---

## 💻 Cross-Platform Compatibility

Optimus is fully compatible and compiled natively for:
* **macOS:** Tested natively on Apple Silicon (M1/M2/M3 chips) and Intel-based Macs.
* **Windows:** Compiles instantly with `dotnet run` on Windows 10/11 using standard Command Prompt, PowerShell, or Visual Studio.
