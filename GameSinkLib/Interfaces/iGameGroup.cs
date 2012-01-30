using System.Collections.Generic;

namespace au.Applications.GameSink {
  public interface iGameGroup {
    List<iSinkable> Games { get; }
  }
}
