using Syncfusion.Maui.RichTextEditor;

namespace ImportExportMarkdown
{
    public partial class MainPage : ContentPage
    {
        private const string PdfContentType = "application/pdf";
        private const string WordContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
        private const string MarkdownContentType = "text/markdown";

        private readonly SaveService saveService = new();
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnPdfExported(object? sender, RichTextEditorExportedEventArgs e)
        {
            await SaveExportedAsync(e, "RichTextEditor.pdf", PdfContentType);
        }

        private async void OnWordExported(object? sender, RichTextEditorExportedEventArgs e)
        {
            await SaveExportedAsync(e, "RichTextEditor.docx", WordContentType);
        }

        private async void OnMarkdownExported(object? sender, RichTextEditorExportedEventArgs e)
        {
            await SaveExportedAsync(e, "RichTextEditor.md", MarkdownContentType);
        }

        public async Task ImportMarkdownFromPathAsync(SfRichTextEditor editor, string filePath)
        {
            string markdown = await File.ReadAllTextAsync(filePath);
            await editor.InsertMarkdownAsync(markdown);
        }

        private async Task SaveExportedAsync(RichTextEditorExportedEventArgs e, string fileName, string contentType)
        {
            if (!e.IsSuccessful || e.Stream == null)
            {
                await ShowMessageAsync("Export failed", e.Message ?? "The document could not be exported.");
                return;
            }

            try
            {
                using (e.Stream)
                {
                    bool saved = await saveService.SaveAsync(fileName, contentType, e.Stream);
                    if (saved)
                    {
                        await ShowMessageAsync("Export completed", $"{fileName} was saved successfully.");
                    }
                }
            }
            catch (Exception ex)
            {
                await ShowMessageAsync("Export failed", ex.Message);
            }
        }

        private static Task ShowMessageAsync(string title, string message)
        {
            return MainThread.InvokeOnMainThreadAsync(async () =>
            {
                var page = Application.Current?.Windows[0].Page;
                if (page != null)
                {
                    await page.DisplayAlertAsync(title, message, "OK");
                }
            });
        }

    }


    /// <summary>
    /// Persists an exported document. The editor only generates the document; where it is
    /// stored is decided by the application through the platform implementations of this class.
    /// </summary>
    public partial class SaveService
    {
        /// <summary>
        /// Saves the exported document stream to a user-selected or platform-appropriate location.
        /// </summary>
        /// <param name="fileName">The file name, including the extension (for example "Document.pdf").</param>
        /// <param name="contentType">The MIME type of the document.</param>
        /// <param name="stream">The exported document stream.</param>
        /// <returns><see langword="true"/> when the file was saved; <see langword="false"/> when the user cancelled.</returns>
        public partial Task<bool> SaveAsync(string fileName, string contentType, MemoryStream stream);
    }

}
