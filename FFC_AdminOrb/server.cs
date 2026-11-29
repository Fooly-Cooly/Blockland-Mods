//-----------------------------------------------------------------------------
// FFC_AdminOrb - Admin Orb Customizer Plugin for System_FFC
//-----------------------------------------------------------------------------
// Author: Fooly Cooly
//-----------------------------------------------------------------------------

ForceRequiredAddOn("System_FFC");

echo("\n--------- Loading FFC_AdminOrb Datablocks ---------");
exec("./content/ffc_orbs.cs");

echo("\n--------- Initializing FFC_AdminOrb Server --------");
exec("./server/ffc_orb.cs");
