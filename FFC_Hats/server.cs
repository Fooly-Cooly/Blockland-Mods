//-----------------------------------------------------------------------------
// FFC_Hats - Hats & Custom Heads Plugin for System_FFC
//-----------------------------------------------------------------------------
// Author: Fooly Cooly
//-----------------------------------------------------------------------------

ForceRequiredAddOn("System_FFC");

echo("\n--------- Initializing FFC_Hats Server --------");
exec("./server/ffc_head.cs");

echo("\n--------- Loading FFC_Hats Datablocks ---------");
exec("./content/ffc_hats.cs");
exec("./content/ffc_heads.cs");
