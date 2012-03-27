using System.Collections.Generic;
using System.IO;
using System.Diagnostics;

namespace au.Applications.GameSink {
  /// <summary>
  /// List of files to sync.
  /// </summary>
  public class SinkFileList {
    private string _basePath = null;
    private bool _overrideBasePath = false;
    private List<string> _absFilenames = new List<string>();
    private List<string> _relFilenames = null;

    /// <summary>
    /// The deepest path common to all files in the list.
    /// </summary>
    public string BasePath { 
      get {
        if(string.IsNullOrEmpty(_basePath))
          Normalize();
        return _basePath; 
      }
      set {
        _basePath = value;
        _overrideBasePath = true;
      }
    }

    /// <summary>
    /// The list of files, relative to BasePath.
    /// </summary>
    public List<string> RelFilenames {
      get {
        if(_relFilenames == null)
          if(_overrideBasePath)
            Relativize();
          else
            Normalize();
        return _relFilenames;
      }
    }

    /// <summary>
    /// The list of files in absolute paths.
    /// </summary>
    public List<string> AbsFilenames {
      get { return _absFilenames; }
    }

    /// <summary>
    /// Add all files and directories in the specified directory to the list.
    /// </summary>
    /// <param name="absDir">Full path to directory containing files and directories to add</param>
    public void AddEverything(string absDir) {
      AddEverything(new DirectoryInfo(absDir));
    }

    /// <summary>
    /// Add all files and directories in the specified directory to the list.
    /// </summary>
    /// <param name="dir">Directory containing files and directories to add</param>
    public void AddEverything(DirectoryInfo dir) {
      if(dir.Exists) {
        foreach(DirectoryInfo subdir in dir.GetDirectories())
          AddEverything(subdir);
        foreach(FileInfo file in dir.GetFiles())
          _absFilenames.Add(file.FullName);
      } else {
        Trace.WriteLine("SinkFileList.AddAllFiles() ERROR unable to add files from " + dir.FullName + " because the directory does not exist.");
      }
    }

    /// <summary>
    /// Add all files in a directory and matching a filter to the list.
    /// </summary>
    /// <param name="dir">Directory containing files to add</param>
    /// <param name="filter">File filter such as *.sav</param>
    public void AddFiles(DirectoryInfo dir, string filter) {
      if(dir.Exists){
      foreach(FileInfo file in dir.GetFiles(filter))
        _absFilenames.Add(file.FullName);
      if(!_overrideBasePath)
        _basePath = null;
      _relFilenames = null;
      } else {
        Trace.WriteLine("SinkFileList.AddFiles() ERROR unable to add files from " + dir.FullName + " because the directory does not exist.");
      }
    }

    /// <summary>
    /// Add all files in a directory and matching a filter to the list.
    /// </summary>
    /// <param name="absDir">Full path to directory containing files to add</param>
    /// <param name="filter">File filter such as *.sav</param>
    public void AddFiles(string absDir, string filter) {
      if(Directory.Exists(absDir)) {
        foreach(string file in Directory.GetFiles(absDir, filter))
          _absFilenames.Add(file);
        if(!_overrideBasePath)
          _basePath = null;
        _relFilenames = null;
      } else {
        Trace.WriteLine("SinkFileList.AddFiles() ERROR unable to add files from " + absDir + " because the directory does not exist.");
      }
    }

    /// <summary>
    /// Add all files in a directory to the list.
    /// </summary>
    /// <param name="dir">Directory containing files to add</param>
    public void AddFiles(DirectoryInfo dir) {
      AddFiles(dir, "*.*");
    }

    /// <summary>
    /// Add all files in a directory to the list.
    /// </summary>
    /// <param name="absDir">Full path to directory containing files to add</param>
    public void AddFiles(string absDir) {
      AddFiles(absDir, "*.*");
    }

    /// <summary>
    /// Add a file to the list.
    /// </summary>
    /// <param name="file">File to add</param>
    public void AddFile(FileInfo file) {
      AddFile(file.FullName);
    }
    
    /// <summary>
    /// Add a file to the list.
    /// </summary>
    /// <param name="absFilename">Full path to file to add</param>
    public void AddFile(string absFilename) {
      _absFilenames.Add(absFilename);
      // since a new file was added, we may have changed the base path.  clearing these variables makes it regenerate.
      if(!_overrideBasePath)
        _basePath = null;
      _relFilenames = null;
    }

    /// <summary>
    /// Find file paths relative to the base path.
    /// </summary>
    private void Relativize() {
      _relFilenames = new List<string>();
      foreach (string absFile in _absFilenames)
        _relFilenames.Add(absFile.Substring(_basePath.Length).TrimStart(Path.DirectorySeparatorChar));
    }

    /// <summary>
    /// Find the deepest common path and then the relative paths for all files in the list.
    /// </summary>
    private void Normalize() {
      _basePath = null;
      foreach(string absFile in _absFilenames)
        if(string.IsNullOrEmpty(_basePath))
          _basePath = Path.GetDirectoryName(absFile);
        else
          _basePath = FindBasePath(_basePath, Path.GetDirectoryName(absFile));
      Relativize();
    }

    /// <summary>
    /// Find the deepest common path between two paths.
    /// </summary>
    /// <param name="path1">First path to compare</param>
    /// <param name="path2">Second path to compare</param>
    /// <returns>Deepest common path</returns>
    private string FindBasePath(string path1, string path2) {
      if(path2.StartsWith(path1))
        return path1;
      if(path1.StartsWith(path2))
        return path2;
      return FindBasePath(SplitPath(path1), SplitPath(path2), 0);
    }

    /// <summary>
    /// Split a path into an array of directory names.
    /// </summary>
    /// <param name="path">Full path to split</param>
    /// <returns>Array of directory names in the path</returns>
    private string[] SplitPath(string path) {
      Stack<string> pieces = new Stack<string>();
      for(DirectoryInfo dir = new DirectoryInfo(path); dir != null; dir = dir.Parent)
        pieces.Push(dir.Name);
      return pieces.ToArray();
    }

    /// <summary>
    /// Find the deepest common path between two paths, starting at the specified depth.
    /// </summary>
    /// <param name="path1">First path to compare, split by path separator</param>
    /// <param name="path2">Second path to compare, split by path separator</param>
    /// <param name="depth">Depth to start comparing at</param>
    /// <returns>Deepest common path</returns>
    private string FindBasePath(string[] path1, string[] path2, int depth) {
      if(path1.Length > depth && path2.Length > depth && path1[depth] == path2[depth])
        return Path.Combine(path1[depth], FindBasePath(path1, path2, depth + 1));
      return "";
    }
  }
}
