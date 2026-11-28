using UnityEngine;
using System.IO;

public static class FileLogging
{
    private static readonly string datapath = Application.persistentDataPath;

    public static void CreateCSV(string filename, string content) 
    {
        string path = GetFilepath(filename);
        if(!File.Exists(path))
            File.WriteAllText(path, content);
    }

    public static void AppendCSV(string filename, string[] content) 
    {
        string path = GetFilepath(filename);
        File.AppendAllLines(path, content);
    }

    public static void DeleteFile(string filename) 
    {
        string path = GetFilepath(filename);
        if(File.Exists(path))
            File.Delete(path);
    }

    private static string GetFilepath(string filename) 
    {
        return Path.Combine(datapath, filename);
    }
}
