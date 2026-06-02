using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using optimus.Models;
using optimus.Services;

namespace optimus
{
    public partial class MainWindow : Window
    {
        private readonly Dictionary<string, Conversation> _conversations = new Dictionary<string, Conversation>();
        private string _activeConversationId = "";

        private readonly IChatService _chatService;
        private readonly ILanguageDetector _languageDetector;

        public MainWindow()
        {
            InitializeComponent();

            _chatService = new GroqChatService();
            _languageDetector = new LanguageDetector();

            // Register event for Enter key press on TextBox
            InputTextBox.KeyDown += OnInputTextBoxKeyDown;

            // 1. Pre-populate simulated past conversations (fully interactive!)
            PrePopulateSessions();

            // 2. Create the initial active conversation
            var defaultChat = new Conversation("New Chat...");
            _conversations[defaultChat.Id] = defaultChat;
            _activeConversationId = defaultChat.Id;

            // 3. Load the initial active conversation
            LoadConversation(defaultChat.Id);

            // Focus input text box on startup
            Dispatcher.UIThread.Post(() => InputTextBox.Focus());
        }

        private void PrePopulateSessions()
        {
            // Session 1: C# Translation API (26 minutes ago)
            var chat1 = new Conversation("Building C# Translation API")
            {
                CreatedAt = DateTime.Now.AddMinutes(-26)
            };
            chat1.Messages.Add(new Message("Hello! Can you help me design a C# translation API?", MessageSender.User));
            chat1.Messages.Add(new Message("Sure! You should design a clean, extensible C# architecture with a TranslationService, an ITranslator interface, and custom models for requests and responses. Let me know if you would like a code template!", MessageSender.Bot));
            _conversations[chat1.Id] = chat1;

            // Session 2: AI Agent Capabilities (13 days ago)
            var chat2 = new Conversation("Understanding AI Agent Cap...")
            {
                CreatedAt = DateTime.Now.AddDays(-13)
            };
            chat2.Messages.Add(new Message("Explain what AI Agent capabilities are.", MessageSender.User));
            chat2.Messages.Add(new Message("AI Agent capabilities include reasoning, planning, tool usage, memory storage, and executing code in secure sandboxes. They enable highly complex problem solving! Let me know if you want to explore any specific area.", MessageSender.Bot));
            _conversations[chat2.Id] = chat2;
        }

        private void LoadConversation(string conversationId)
        {
            if (!_conversations.ContainsKey(conversationId))
                return;

            _activeConversationId = conversationId;
            var chat = _conversations[conversationId];

            // Clear active chat message stack
            ChatStack.Children.Clear();

            // If it's a completely new empty chat, add the initial bot greeting message
            if (chat.Messages.Count == 0)
            {
                string greeting = "Hello! I am Optimus, an advanced AI assistant ready to help you with any topic. How can I assist you today?";
                chat.Messages.Add(new Message(greeting, MessageSender.Bot));
            }

            // Draw all messages in the conversation history
            foreach (var msg in chat.Messages)
            {
                RenderMessageBubble(msg.Content, msg.Sender);
            }

            // Refresh sidebar highlighting and lists
            RenderSidebar();

            InputTextBox.Focus();
            ScrollToBottom();
        }

        private void RenderSidebar()
        {
            HistoryStack.Children.Clear();

            // Sort conversations in descending order of creation (newest at the top)
            var list = new List<Conversation>(_conversations.Values);
            list.Sort((a, b) => b.CreatedAt.CompareTo(a.CreatedAt));

            foreach (var chat in list)
            {
                bool isActive = chat.Id == _activeConversationId;

                var historyBtn = new Button
                {
                    Background = Brush.Parse("Transparent"),
                    BorderThickness = new Thickness(0),
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch,
                    Padding = new Thickness(0)
                };

                var borderContainer = new Border
                {
                    CornerRadius = new CornerRadius(6),
                    Background = Brush.Parse(isActive ? "#1e293b" : "Transparent"), // Active highlight
                    Margin = new Thickness(15, 2),
                    Padding = new Thickness(10, 8)
                };

                var grid = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitions("Auto, *, Auto")
                };

                var icon = new TextBlock 
                { 
                    Text = "💬", 
                    FontSize = 13, 
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center 
                };
                Grid.SetColumn(icon, 0);

                var title = new TextBlock
                {
                    Text = chat.Title,
                    FontSize = 13,
                    Foreground = Brush.Parse(isActive ? "#ffffff" : "#cbd5e1"),
                    FontWeight = isActive ? FontWeight.SemiBold : FontWeight.Normal,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    Margin = new Thickness(10, 0, 5, 0),
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                };
                Grid.SetColumn(title, 1);

                // Set standard time display
                string timeStr = "now";
                if (chat.Title == "Building C# Translation API") timeStr = "26m";
                else if (chat.Title == "Understanding AI Agent Cap...") timeStr = "13d";
                else
                {
                    var diff = DateTime.Now - chat.CreatedAt;
                    if (diff.TotalMinutes < 1) timeStr = "now";
                    else if (diff.TotalMinutes < 60) timeStr = $"{(int)diff.TotalMinutes}m";
                    else timeStr = $"{(int)diff.TotalHours}h";
                }

                var time = new TextBlock 
                { 
                    Text = timeStr, 
                    FontSize = 11, 
                    Foreground = Brush.Parse("#64748b"), 
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center 
                };
                Grid.SetColumn(time, 2);

                grid.Children.Add(icon);
                grid.Children.Add(title);
                grid.Children.Add(time);

                borderContainer.Child = grid;
                historyBtn.Content = borderContainer;

                // Clicking switches the active conversation instantly!
                string targetId = chat.Id;
                historyBtn.Click += (s, e) => LoadConversation(targetId);

                HistoryStack.Children.Add(historyBtn);
            }
        }

        private void OnInputTextBoxKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                SendMessage();
            }
        }

        private void OnSendButtonClick(object? sender, RoutedEventArgs e)
        {
            SendMessage();
        }

        private async void SendMessage()
        {
            string userText = InputTextBox.Text?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(userText))
                return;

            // Clear input and focus
            InputTextBox.Text = "";
            InputTextBox.Focus();

            var activeChat = _conversations[_activeConversationId];

            // 1. Add User Message to active conversation state
            activeChat.Messages.Add(new Message(userText, MessageSender.User));

            // 2. Render User Message Bubble
            RenderMessageBubble(userText, MessageSender.User);

            // 3. If this is the first user query, summarize and rename the chat using LLM in the background!
            if (activeChat.Title == "New Chat...")
            {
                // Set temporary title immediately so the UI is responsive
                string tempSummary = userText.Length > 24 ? userText.Substring(0, 24) + "..." : userText;
                activeChat.Title = tempSummary;
                RenderSidebar();

                // Trigger background LLM-based summarization (non-blocking)
                _ = Task.Run(async () =>
                {
                    try
                    {
                        string llmSummary = await _chatService.GetConversationTitleAsync(userText);
                        if (!string.IsNullOrWhiteSpace(llmSummary) && activeChat.Title == tempSummary)
                        {
                            activeChat.Title = llmSummary;
                            
                            // Re-render sidebar on the UI Thread
                            Dispatcher.UIThread.Post(() => RenderSidebar());
                        }
                    }
                    catch
                    {
                        // Fallback remains as tempSummary
                    }
                });
            }

            // 4. Disable UI Controls during API call
            SetInputEnabled(false);

            // 5. Detect Language and Set Loading Panel
            string detectedLang = _languageDetector.DetectLanguage(userText);
            
            LoadingText.Text = "Optimus is responding...";
            LoadingPanel.IsVisible = true;

            // Scroll to end after showing loading panel
            ScrollToBottom();

            try
            {
                // 6. Request response from API asynchronously
                string botResponse = await _chatService.GetResponseAsync(userText, detectedLang);

                // 7. Add Bot Message to active conversation state
                activeChat.Messages.Add(new Message(botResponse, MessageSender.Bot));

                // 8. Render Bot Message Bubble
                RenderMessageBubble(botResponse, MessageSender.Bot);
            }
            catch (Exception ex)
            {
                // 9. Show modern error modal overlay in case of failure
                ShowError(ex.Message);
            }
            finally
            {
                // 10. Hide loading panel and restore UI controls
                LoadingPanel.IsVisible = false;
                SetInputEnabled(true);
                InputTextBox.Focus();
                ScrollToBottom();
            }
        }

        private void RenderMessageBubble(string text, MessageSender sender)
        {
            var bubbleBorder = new Border
            {
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(14, 10),
                Margin = new Thickness(0, 5, 0, 5),
                MaxWidth = 310
            };

            // Using SelectableTextBlock so users can highlight and copy text
            var textBlock = new SelectableTextBlock
            {
                Text = text,
                TextWrapping = TextWrapping.Wrap,
                FontSize = 13.5
            };

            if (sender == MessageSender.User)
            {
                bubbleBorder.Background = Brush.Parse("#059669"); // Emerald Green
                bubbleBorder.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right;
                textBlock.Foreground = Brush.Parse("#ffffff");
            }
            else
            {
                bubbleBorder.Background = Brush.Parse("#1d4ed8"); // Deep Royal Blue
                bubbleBorder.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left;
                textBlock.Foreground = Brush.Parse("#ffffff");
            }

            bubbleBorder.Child = textBlock;
            ChatStack.Children.Add(bubbleBorder);

            ScrollToBottom();
        }

        private void SetInputEnabled(bool isEnabled)
        {
            InputTextBox.IsEnabled = isEnabled;
            SendButton.IsEnabled = isEnabled;
        }

        private void ScrollToBottom()
        {
            Dispatcher.UIThread.Post(() => ChatScrollViewer.ScrollToEnd(), DispatcherPriority.Background);
        }

        private void ShowError(string errorMessage)
        {
            ErrorText.Text = errorMessage;
            ErrorOverlay.IsVisible = true;
        }

        private void OnErrorCloseClick(object? sender, RoutedEventArgs e)
        {
            ErrorOverlay.IsVisible = false;
            InputTextBox.Focus();
        }

        // --- NEW SIDEBAR ACTIONS ---

        private void OnNewConversationClick(object? sender, RoutedEventArgs e)
        {
            // 1. Create a fresh conversation state
            var newChat = new Conversation("New Chat...");
            _conversations[newChat.Id] = newChat;

            // 2. Load the newly created conversation (will automatically add greeting and draw)
            LoadConversation(newChat.Id);
        }

        private void OnStaticHistoryClick(object? sender, RoutedEventArgs e)
        {
            // Handled dynamically now! RenderSidebar hooks up LoadConversation.
        }
    }
}