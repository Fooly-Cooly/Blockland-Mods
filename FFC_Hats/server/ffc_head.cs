//-----------------------------------------------------------------------------
// FFC_Hats - Shortcut Commands
// Note: Core registry (FFC_AddHead) and /head live in System_FFC.
//-----------------------------------------------------------------------------

function serverCmdPedoMe(%cl)   { serverCmdHead(%cl, "bear"); }
function serverCmdBearMe(%cl)   { serverCmdHead(%cl, "bear"); }
function serverCmdBeakMe(%cl)   { serverCmdHead(%cl, "beak"); }
function serverCmdShellMe(%cl)  { serverCmdHead(%cl, "shell"); }
function serverCmdMajoraMe(%cl) { serverCmdHead(%cl, "majora"); }
function serverCmdSkeleMe(%cl)  { serverCmdHead(%cl, "skele"); }
function serverCmdGhostHead(%cl){ serverCmdHead(%cl, "ghost"); }

