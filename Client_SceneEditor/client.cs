//-----------------------------------------------------------------------------
// Client_SceneEditor
// Classic Torque Game Engine World Editor & Tools for Blockland
// Updated by Fooly Cooly
//-----------------------------------------------------------------------------

echo("\n--------- Initializing Client Add-On: Scene Editor ---------");

// Ensure this add-on directory is registered in mod paths so C++ engine finds editor/ handles
%addonPath = filePath($Con::File);
if(%addonPath $= "")
	%addonPath = "Add-Ons/Client_SceneEditor";

if(strPos(getModPaths(), %addonPath) == -1)
{
	setModPaths(getModPaths() @ ";" @ %addonPath);
}

exec("./editor.cs");
exec("./particleEditor.cs");
exec("./GuiEditorGui.gui");
exec("./ParticleEditor.gui");
