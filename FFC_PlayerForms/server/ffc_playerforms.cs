//-----------------------------------------------------------------------------
// FFC_PlayerForms - Shortcut Commands & Registrations
// Note: Core registry (FFC_AddForm) and /form live in System_FFC.
//-----------------------------------------------------------------------------

//-- Shortcut Commands --------------------------------------------------------
function serverCmdDogMe(%cl)    { serverCmdTransformMe(%cl, "dog"); }
function serverCmdMonkeyMe(%cl) { serverCmdTransformMe(%cl, "monkey"); }
function serverCmdHorseMe(%cl)  { serverCmdTransformMe(%cl, "horse"); }
function serverCmdLegoMe(%cl)   { serverCmdTransformMe(%cl, "minifig"); }
function serverCmdBetaMe(%cl)   { serverCmdTransformMe(%cl, "beta"); }

//-- Register Default Forms ---------------------------------------------------
FFC_AddForm("dog", "DogArmor", "Playable pet dog");
FFC_AddForm("monkey", "MonkeyArmor", "Playable monkey");
if(isObject(HorseArmor))
	FFC_AddForm("horse", "HorseArmor", "Rideable/playable horse");
