using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace au.Applications.GameSink.UI {
  /// <summary>
  /// IconExtractor can extract a large or small icon from an executable file in full color.
  /// </summary>
  public static class IconExtractor {
    [StructLayout(LayoutKind.Sequential)]
    private struct SHFILEINFO {
      public IntPtr hIcon;
      public IntPtr iIcon;
      public uint dwAttributes;
      [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
      public string szDisplayName;
      [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
      public string szTypeName;
    };
    private const uint SHGFI_ICON = 0x100;
    private const uint SHGFI_LARGEICON = 0x0;
    private const uint SHGFI_SMALLICON = 0x1;

    [DllImport("shell32.dll")]
    private static extern IntPtr SHGetFileInfo(string pszPath, uint dwFileAttributes, ref SHFILEINFO psfi, uint cbSizeFileInfo, uint uFlags);

    public static Icon ExtractSmall(string filename) {
      SHFILEINFO sfi = new SHFILEINFO();
      SHGetFileInfo(filename, 0, ref sfi, (uint)Marshal.SizeOf(sfi), SHGFI_ICON | SHGFI_SMALLICON);
      return Icon.FromHandle(sfi.hIcon);
    }

    public static Icon ExtractLarge(string filename) {
      SHFILEINFO sfi = new SHFILEINFO();
      SHGetFileInfo(filename, 0, ref sfi, (uint)Marshal.SizeOf(sfi), SHGFI_ICON | SHGFI_LARGEICON);
      return Icon.FromHandle(sfi.hIcon);
    }
  }
}
