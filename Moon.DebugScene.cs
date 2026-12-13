#if DEBUG

using System.Collections.Generic;
using Godot.Editor;

namespace Godot.MoonPlugin;

public partial class MoonMain
{

    private string _lastPath = "";

    private void UpdateDebugScene()
    {
        var root = EditorInterface.Singleton.GetEditedSceneRoot();
        if (root == null) return;

        var path = root.SceneFilePath;
        if (path == _lastPath) return;
        _lastPath = path;

        var param = new Dictionary<string, Variant>
        {
            { "path", path }
        };

        MoonEditor.UpdateDebugParam("moon_debug_scene", param);
    }

}

#endif    
