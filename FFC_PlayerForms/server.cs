//-----------------------------------------------------------------------------
// FFC_PlayerForms - Custom Player Models Plugin for System_FFC
//-----------------------------------------------------------------------------
// Author: Fooly Cooly
//-----------------------------------------------------------------------------

ForceRequiredAddOn("System_FFC");
ForceRequiredAddOn("Vehicle_Horse");

echo("\n--------- Loading FFC_PlayerForms Datablocks ---------");
exec("./content/ffc_dog.cs");
exec("./content/ffc_monkey.cs");
if(isFile("base/data/shapes/player/minifig.dts"))
	exec("./content/ffc_minifig.cs");
if(isFile("base/data/shapes/player/mBeta.dts"))
	exec("./content/ffc_beta.cs");

echo("\n--------- Initializing FFC_PlayerForms Server --------");
exec("./server/ffc_playerforms.cs");
