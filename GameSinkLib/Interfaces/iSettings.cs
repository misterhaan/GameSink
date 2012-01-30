using System.Xml;

namespace au.Applications.GameSink {
  /// <summary>
  /// Interface for GameSink settings classes.
  /// </summary>
  public interface iSettings {
    /// <summary>
    /// Fill an XML node with the settings.
    /// </summary>
    /// <param name="owner">XML node that will contain these settings</param>
    void ToXml(XmlNode root);

    /// <summary>
    /// Read settings from an XML node.
    /// </summary>
    /// <param name="root">XML node that contains these settings</param>
    void FromXml(XmlNode root);
  }
}
