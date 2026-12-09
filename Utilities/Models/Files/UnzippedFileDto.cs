using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Files;

namespace Apps.Utilities.Models.Files;

public record UnzippedFileDto(FileReference File, string FullPath, string FileName, string FolderPath)
{
    [Display("File")]
    public FileReference File { get; set; } = File;

    [Display("Full path")]
    public string FullPath { get; set; } = FullPath;

    [Display("File name")]
    public string FileName { get; set; } = FileName;

    [Display("File name without extension")]
    public string FileNameWithoutExtension { get; set; } = Path.GetFileNameWithoutExtension(FileName);

    [Display("Folder path")]
    public string FolderPath { get; set; } = FolderPath;
}
