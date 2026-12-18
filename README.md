# Import and Export Markdown in .NET MAUI Rich Text Editor

This example demonstrates how to import and export Markdown content using the Syncfusion .NET MAUI Rich Text Editor (`SfRichTextEditor`) control. Users can import Markdown files, edit and format the content, and export it as a Markdown (`.md`) file.

## Sample

Add the Syncfusion Rich Text Editor namespace and configure the Markdown import and export toolbar items in `MainPage.xaml`:

```xaml
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:rte="clr-namespace:Syncfusion.Maui.RichTextEditor;assembly=Syncfusion.Maui.RichTextEditor"
             x:Class="ImportExportMarkdown.MainPage">
    <Grid Padding="10">
        <rte:SfRichTextEditor TValue="HTML"
                              ToolbarPosition="Top"
                              MarkdownExported="OnMarkdownExported">
            <rte:SfRichTextEditor.ToolbarItems>
                <rte:RichTextToolbarItem Type="Undo" />
                <rte:RichTextToolbarItem Type="Redo" />
                <rte:RichTextToolbarItem Type="Separator" />
                <rte:RichTextToolbarItem Type="ImportMarkdown" />
                <rte:RichTextToolbarItem Type="ExportMarkdown" />
                <rte:RichTextToolbarItem Type="Separator" />
                <rte:RichTextToolbarItem Type="Bold" />
                <rte:RichTextToolbarItem Type="Italic" />
                <rte:RichTextToolbarItem Type="Underline" />
            </rte:SfRichTextEditor.ToolbarItems>
        </rte:SfRichTextEditor>
    </Grid>
</ContentPage>
```

### Import Markdown

The **Import Markdown** toolbar item allows users to select Markdown content for import. To insert Markdown content from a file path programmatically, read the file and call `InsertMarkdownAsync`:

```csharp
public async Task ImportMarkdownFromPathAsync(SfRichTextEditor editor, string filePath)
{
    string markdown = await File.ReadAllTextAsync(filePath);
    await editor.InsertMarkdownAsync(markdown);
}
```

This helper method is included in the sample code and can be called when a valid file path is available.

### Export Markdown

The **Export Markdown** toolbar item triggers the `MarkdownExported` event. Handle the event to save the exported stream as a `.md` file:

```csharp
private async void OnMarkdownExported(object? sender, RichTextEditorExportedEventArgs e)
{
    await SaveExportedAsync(e, "RichTextEditor.md", "text/markdown");
}

private async Task SaveExportedAsync(
    RichTextEditorExportedEventArgs e, string fileName, string contentType)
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
```

The sample uses a `SaveService` with platform-specific implementations to save exported files to an appropriate location. The `saveService` field and `ShowMessageAsync` helper are defined in the sample's `MainPage.xaml.cs`.

The complete sample also includes Word import/export and PDF export toolbar options, along with their service settings and export event handlers.

## Requirements to run the demo

To run the demo, refer to the [System Requirements for .NET MAUI](https://help.syncfusion.com/maui/system-requirements).

## Troubleshooting

### Path too long exception

If you encounter a path too long exception while building this example project, close Visual Studio, rename the repository folder to a shorter name, and rebuild the project.

## License

Syncfusion® has no liability for any damage or consequence that may arise from using or viewing the samples. The samples are for demonstrative purposes. If you choose to use or access the samples, you agree to not hold Syncfusion® liable, in any form, for any damage related to use, for accessing, or viewing the samples. By accessing, viewing, or seeing the samples, you acknowledge and agree Syncfusion®'s samples will not allow you seek injunctive relief in any form for any claim related to the sample. If you do not agree to this, do not view, access, utilize, or otherwise do anything with Syncfusion®'s samples.
