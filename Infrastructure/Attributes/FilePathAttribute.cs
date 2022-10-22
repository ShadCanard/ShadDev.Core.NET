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
    private readonly bool asXml;
    public FilePathAttribute(string path, bool SerializeAsXml = false)
    {
        this.filePath = path;
        this.asXml = SerializeAsXml;
        filePath = filePath.Replace(@"{DATA}\", @"{ROOT}\Data\");
        filePath = filePath.Replace(@"{ROOT}\", AppDomain.CurrentDomain.BaseDirectory);
    }

    public string Path
    {
        get { return filePath; }
    }

    public bool AsXml
    {
        get { return asXml; }
    }
}