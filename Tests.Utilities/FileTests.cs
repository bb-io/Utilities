using Apps.Utilities.Actions;
using Apps.Utilities.Models.Files;
using Apps.Utilities.Models.Shared;
using Apps.Utilities.Models.Texts;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Files;
using Blackbird.Filters.Enums;
using Tests.Utilities.Base;

namespace Tests.Utilities
{
    [TestClass]
    public class FileTests : TestBase
    {
        private Files _fileActions;

        [TestInitialize]
        public void Init()
        {
            var outputDirectory = Path.Combine(GetTestFolderPath(), "Output");
            if (Directory.Exists(outputDirectory))
                Directory.Delete(outputDirectory, true);
            Directory.CreateDirectory(outputDirectory);

            _fileActions = new Files(InvocationContext, FileManager);
        }

        [TestMethod]
        public async Task UnzipFiles_ZipFileInput_Success()
        {
            // Arrange
            var file = new FileReference { Name = "Archive.zip" };

            // Act
            var response = await _fileActions.UnzipFiles(new FileDto
            {
                File = file
            });

            // Assert
            PrintJsonResult(response.Files);
            Assert.IsNotNull(response.Files);
        }

        [TestMethod]
        public async Task UnzipFiles_NotZipFileInput_ThrowsPluginMisconfigurationException()
        {
            var file = new FileReference { Name = "test.txt" };
            var fileDto = new FileDto
            {
                File = file
            };

            await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => _fileActions.UnzipFiles(fileDto));
        }

        [TestMethod]
        public async Task ToZipFiles_Success()
        {
            var file1 = new FileReference { Name = "lookup.json" };
            var file2 = new FileReference { Name = "multiple_meta.xml" };
            var file3 = new FileReference { Name = "multiple_namespace.xml" };
            var response = await _fileActions.ToZipFiles(new FilesToZipRequest
            {
                Files = new[] { file1, file2, file3 }
            });

            Assert.IsNotNull(response.File);
        }

        [TestMethod]
        public async Task ConvertDocumentToText_ReturnsConvertedText()
        {
            var file = new LoadDocumentRequest { File = new FileReference { Name = "test.pdf" } };

            var response = _fileActions.LoadDocument(file);

            Console.WriteLine(response.Result.Text);
            Assert.IsNotNull(response.Result);
        }

        [TestMethod]
        public async Task SanitizeFileName_ReturnsSucces()
        {
            var file = new FileDto { File = new FileReference { Name = "test.pdf" } };
            var request = new SanitizeRequest { FilterCharacters = new List<string> { "t" } };
            var response = _fileActions.SanitizeFileName(file, request);

            Console.WriteLine(response.File.Name);
            Assert.IsNotNull(response);
        }

        [TestMethod]
        public void ChangeFileName_WithLineBreaks_ThrowsPluginMisconfigurationException()
        {
            var file = new FileDto { File = new FileReference { Name = "test.pdf" } };
            var request = new RenameRequest { Name = "new\r\nname" };

            Assert.ThrowsException<PluginMisconfigurationException>(() => _fileActions.ChangeFileName(file, request));
        }

        [TestMethod]
        public async Task Compare_same_file_returns_true()
        {
            var file = new FileReference { Name = "test.txt" };
            var file2 = new FileReference { Name = "test.txt" };
            var response = await _fileActions.CompareFileContents(new CompareFilesRequest { Files = new List<FileReference> { file, file2 } });
            Assert.IsTrue(response.AreEqual);
        }

        [TestMethod]
        public async Task Compare_different_file_returns_false()
        {
            var file = new FileReference { Name = "test.html" };
            var file2 = new FileReference { Name = "test.txt" };
            var response = await _fileActions.CompareFileContents(new CompareFilesRequest { Files = new List<FileReference> { file, file2 } });
            Assert.IsFalse(response.AreEqual);
        }

        [TestMethod]
        public async Task GetWordCountInFile_ReturnsWordCount()
        {
            // Arrange
            //var request = new FileDto { File = new FileReference { Name = "RevisedQSOFormUpdates2026-27.pptx" } };
            var request = new FileDto { File = new FileReference { Name = "DE_Indeed Workforce Agility Report Final Edit_Updated.idml" } };
            //var request = new FileDto { File = new FileReference { Name = "SEO FAQ SECTIONS.xlsx" } };

            // Act
            var result = await _fileActions.GetWordCountInFile(request);

            // Assert
            Console.WriteLine(result);
            Assert.IsTrue(result != 0);
        }

        [TestMethod]
        public async Task GetWordCountInFile_Xliff12_CountsSourceAndExcludesPlaceholders()
        {
            var request = new FileDto
            {
                File = new FileReference { Name = "WordCount/word-count-1.2.xliff" }
            };

            var result = await _fileActions.GetWordCountInFile(request);

            Assert.AreEqual(6d, result);
        }

        [TestMethod]
        public async Task GetWordCountInFile_Xliff22WithXmlExtension_FiltersMultipleStatuses()
        {
            var request = new FileDto
            {
                File = new FileReference { Name = "WordCount/word-count-2.2.xml" }
            };
            var options = new XliffWordCountOptions
            {
                SegmentStates =
                [
                    SegmentStateHelper.Serialize(SegmentState.Translated),
                    SegmentStateHelper.Serialize(SegmentState.Final),
                ]
            };

            var result = await _fileActions.GetWordCountInFile(request, options);

            Assert.AreEqual(3d, result);
        }

        [TestMethod]
        public async Task GetWordCountInFile_Xliff22_TreatsMissingStatusAsInitial()
        {
            var request = new FileDto
            {
                File = new FileReference { Name = "WordCount/word-count-2.2.xml" }
            };
            var options = new XliffWordCountOptions
            {
                SegmentStates = [SegmentStateHelper.Serialize(SegmentState.Initial)]
            };

            var result = await _fileActions.GetWordCountInFile(request, options);

            Assert.AreEqual(2d, result);
        }

        [TestMethod]
        public async Task GetWordCountInFiles_AppliesStatusFilterOnlyToXliffFiles()
        {
            var request = new FilesWordCountRequest
            {
                Files =
                [
                    new FileReference { Name = "WordCount/word-count-2.2.xml" },
                    new FileReference { Name = "WordCount/word-count-plain.txt" },
                ]
            };
            var options = new XliffWordCountOptions
            {
                SegmentStates = [SegmentStateHelper.Serialize(SegmentState.Reviewed)]
            };

            var result = await _fileActions.GetWordCountInFiles(request, options);

            Assert.AreEqual(8d, result.WordCount);
            Assert.AreEqual(3d, result.FilesWithWordCount[0].WordCount);
            Assert.AreEqual(5d, result.FilesWithWordCount[1].WordCount);
        }

        [TestMethod]
        public async Task GetWordCountInFile_InvalidDeclaredXliff_ThrowsMisconfigurationException()
        {
            var request = new FileDto
            {
                File = new FileReference { Name = "WordCount/invalid.xlf" }
            };

            var exception = await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(
                () => _fileActions.GetWordCountInFile(request));

            StringAssert.Contains(exception.Message, "not a valid XLIFF file");
        }

        [TestMethod]
        public async Task Count_file_Pages_IsSuccess()
        {
            var files = new[]
            {
                new FileReference { Name = "test.docx" },
            };

            var request = new FilesToZipRequest
            {
                Files = files
            };

            var response = await _fileActions.CountPdfPages(request);

            var json = Newtonsoft.Json.JsonConvert.SerializeObject(response);
            Console.WriteLine(json);

            Assert.IsNotNull(response);
        }

        [TestMethod]
        public async Task Convert_Text_To_File_returns_true()
        {
            var response = _fileActions.ConvertTextToDocument(
                new ConvertTextToDocumentRequest
                {
                    Text = "{\"settings\":{}}  ",
                    FileExtension = ".json",
                    Filename = "config"
                });

            Assert.IsNotNull(response.Result);
        }

        [TestMethod]
        public async Task ExtractTextFromDocument_ReturnsExpectedText()
        {
            var request = new ExtractTextFromDocumentRequest
            {
                File = new FileReference { Name = "extract_text_from_document.json" },
                Regex = @"""workflow_id"":\s*""([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12})"",\s*",
                Group = "1"
            };

            // Act
            var response = await _fileActions.ExtractTextFromDocument(request);

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual("e3a1f7d2-8c2b-4e3a-9f1b-7c2e5a1b2c3d", response.ExtractedText);
        }

        [TestMethod]
        public async Task ExtractTextFromDocument_ReturnsReadableRegexMisconfigurationException()
        {
            var request = new ExtractTextFromDocumentRequest
            {
                File = new FileReference { Name = "extract_text_from_document.json" },
                Regex = @"""workflow_id"":\s*""(?P[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12})"",\s*",
                Group = "1"
            };

            await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(
                async () => await _fileActions.ExtractTextFromDocument(request));
        }

        [TestMethod]
        public async Task ReplaceTextInDocument_ReturnsModifiedFile()
        {
            // Arrange
            var request = new ReplaceTextInDocumentRequest
            {
                File = new FileReference { Name = "extract_text_from_document.json" },
                Regex = @"""workflow_id"":\s*""e3a1f7d2-8c2b-4e3a-9f1b-7c2e5a1b2c3d""",
                Replace = @"""workflow_id"": ""12345678-1234-1234-1234-123456789abc"""
            };

            // Act
            var response = await _fileActions.ReplaceTextInDocument(request);

            // Assert
            Assert.IsNotNull(response);
            Assert.IsNotNull(response.File);
        }

        [TestMethod]
        public async Task ReplaceTextInDocument_WithInvalidRegex_ThrowsPluginMisconfigurationException()
        {
            // Arrange
            var request = new ReplaceTextInDocumentRequest
            {
                File = new FileReference { Name = "extract_text_from_document.json" },
                Regex = @"""workflow_id"":\s*""(?P[0-9a-f]{8}""", // Invalid regex with incomplete named group
                Replace = "replacement_text"
            };

            // Act & Assert
            await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(
                async () => await _fileActions.ReplaceTextInDocument(request));
        }

        [TestMethod]
        public async Task ReplaceMultipleTextsInDocument_ReturnsModifiedFile()
        {
            // Arrange
            var request = new FileDto { File = new FileReference { Name = "test.txt" } };
            var regexManyInput = new RegexReplaceMultipleInput
            {
                RegexPatterns = ["t", ","],
                Replacements = ["T", "!"]
            };

            // Act
            var response = await _fileActions.ReplaceMultipleTextsInDocument(request, regexManyInput);

            // Assert
            Assert.IsNotNull(response.File);
        }
    }
}
