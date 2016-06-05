//-----------------------------------------------------------------------------
// Event_setPlayerTransform
// Original by Rotondo
// Edited by Fooly Cooly - Rewrote and optimized 7/8/2014
//-----------------------------------------------------------------------------

function fxDTSBrick::setPlayerTransform(%obj, %dir, %oVel, %cl)
{
	%pl = %cl.player;
	if(getTimeRemaining(%pl.transSchedule))
	{
		cancel(%pl.transSchedule);
		%pl.transSchedule = schedule(1000, 0, '');
		return;
	}
	switch (%dir)
	{	
		case 0 :%rot = getwords(%pl.getTransform(), 3, 6);
		case 1 :%rot = "1 0 0 0";
		case 2 :%rot = "0 0 1 1.57079";
		case 3 :%rot = "0 0 1 3.14159";
		case 4 :%rot = "0 0 1 -1.57079";
	}
	%pos = getwords(%obj.getTransform(), 0, 2);
	%z = 0.1 * %obj.getdatablock().bricksizez;
	%pos = vectorAdd(%pos, "0 0" SPC %z);
	%trans = %pos SPC %rot;
	%pl.setTransform(%trans);
	%pl.transSchedule = schedule(1000, 0, '');
	if(%oVel == 0)
		%pl.setVelocity("0 0 0");
}

registerOutputEvent("fxDTSBrick", "setPlayerTransform","list Player 0 North 1 East 2 South 3 West 4\tbool", 1);