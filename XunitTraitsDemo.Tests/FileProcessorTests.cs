using Xunit;
using XunitTraitsDemo.Core;

namespace XunitTraitsDemo.Tests;

public class FileProcessorTests
{
    private readonly FileProcessor _fileProcessor = new();

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Priority", "Medium")]
    [Trait("Feature", "FileOperations")]
    [Trait("Type", "Async")]
    public async Task WriteFileAsync_ValidInput_CreatesFile()
    {
        var tempFilePath = Path.GetTempFileName();
        var content = "Test content for file writing";

        try
        {
            await _fileProcessor.WriteFileAsync(tempFilePath, content);
            
            Assert.True(File.Exists(tempFilePath));
            var writtenContent = await File.ReadAllTextAsync(tempFilePath);
            Assert.Equal(content, writtenContent);
        }
        finally
        {
            if (File.Exists(tempFilePath))
                File.Delete(tempFilePath);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Priority", "Medium")]
    [Trait("Feature", "FileOperations")]
    [Trait("Type", "Async")]
    public async Task ReadFileAsync_ExistingFile_ReturnsContent()
    {
        var tempFilePath = Path.GetTempFileName();
        var expectedContent = "This is test content";

        try
        {
            await File.WriteAllTextAsync(tempFilePath, expectedContent);
            
            var actualContent = await _fileProcessor.ReadFileAsync(tempFilePath);
            
            Assert.Equal(expectedContent, actualContent);
        }
        finally
        {
            if (File.Exists(tempFilePath))
                File.Delete(tempFilePath);
        }
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "High")]
    [Trait("Feature", "FileOperations")]
    [Trait("Type", "Exception")]
    public async Task ReadFileAsync_NonExistentFile_ThrowsFileNotFoundException()
    {
        var nonExistentPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        
        await Assert.ThrowsAsync<FileNotFoundException>(() => 
            _fileProcessor.ReadFileAsync(nonExistentPath));
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "High")]
    [Trait("Feature", "FileOperations")]
    [Trait("Type", "Validation")]
    public async Task WriteFileAsync_EmptyPath_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _fileProcessor.WriteFileAsync("", "content"));
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Priority", "Low")]
    [Trait("Feature", "FileOperations")]
    [Trait("Type", "Slow")]
    public void GetFileSize_ExistingFile_ReturnsCorrectSize()
    {
        var tempFilePath = Path.GetTempFileName();
        var content = "This content has a specific length";

        try
        {
            File.WriteAllText(tempFilePath, content);
            
            var fileSize = _fileProcessor.GetFileSize(tempFilePath);
            
            Assert.Equal(content.Length, fileSize);
        }
        finally
        {
            if (File.Exists(tempFilePath))
                File.Delete(tempFilePath);
        }
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Medium")]
    [Trait("Feature", "FileOperations")]
    [Trait("Type", "Exception")]
    public void GetFileSize_NonExistentFile_ThrowsFileNotFoundException()
    {
        var nonExistentPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        
        Assert.Throws<FileNotFoundException>(() => 
            _fileProcessor.GetFileSize(nonExistentPath));
    }
}