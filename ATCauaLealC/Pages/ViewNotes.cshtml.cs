using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ATCauaLealC.Pages;

public class ViewNotesModel : PageModel
{
    private readonly IWebHostEnvironment _environment;

    public ViewNotesModel(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    [BindProperty]
    public string NoteContent { get; set; } = string.Empty;

    public List<string> Files { get; set; } = new();
    public string? SelectedFile { get; set; }
    public string? SelectedContent { get; set; }

    public void OnGet(string? fileName)
    {
        LoadFiles();

        if (string.IsNullOrWhiteSpace(fileName))
        {
            return;
        }

        SelectedFile = Path.GetFileName(fileName);

        if (!Files.Contains(SelectedFile))
        {
            SelectedFile = null;
            return;
        }

        string filePath = Path.Combine(GetFilesDirectory(), SelectedFile);
        SelectedContent = System.IO.File.ReadAllText(filePath);
    }

    public IActionResult OnPost()
    {
        if (string.IsNullOrWhiteSpace(NoteContent))
        {
            ModelState.AddModelError(nameof(NoteContent), "Informe o conteúdo da anotação.");
            LoadFiles();
            return Page();
        }

        string fileName = $"nota_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
        string filePath = Path.Combine(GetFilesDirectory(), fileName);

        System.IO.File.WriteAllText(filePath, NoteContent);

        return RedirectToPage("/ViewNotes", new { fileName });
    }

    private void LoadFiles()
    {
        string filesDirectory = GetFilesDirectory();

        Files = Directory
            .GetFiles(filesDirectory, "*.txt")
            .Select(Path.GetFileName)
            .Where(fileName => fileName is not null)
            .Cast<string>()
            .OrderByDescending(fileName => fileName)
            .ToList();
    }

    private string GetFilesDirectory()
    {
        string filesDirectory = Path.Combine(_environment.WebRootPath, "files");

        Directory.CreateDirectory(filesDirectory);

        return filesDirectory;
    }
}
