using System;

/// <summary>
/// Use this to register a serialized file the path of the file to generate.
/// Is dynamic. Use {ROOT}\ to set to exe BaseDirectory.
/// Use {DATA}\ to set to the Root's Data directory
/// </summary>
[System.AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
public sealed class FilePathAttribute : Attribute
{
    readonly string filePath;
    readonly FileType fileType;

    public FilePathAttribute(string path, FileType fileType = FileType.Json, bool SerializeAsXml = false)
    {
        this.filePath = path;
        filePath = filePath.ConvertFilePath();
        this.fileType = fileType;
    }

    public string Path
    {
        get { return filePath; }
    }

    public FileType FileType
    {
        get { return fileType; }
    }
}


public enum FileType
{
    Binary,
    Xml,
    Json
}