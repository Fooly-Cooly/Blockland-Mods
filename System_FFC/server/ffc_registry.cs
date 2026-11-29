//-----------------------------------------------------------------------------
// System_FFC - Core Plugin Registries & Base Commands
//-----------------------------------------------------------------------------

//=============================================================================
// 1. ADMIN ORB REGISTRY & COMMANDS
//=============================================================================

function FFC_AddOrb(%name, %image, %desc)
{
	if(!isObject(FFC_Orb))
		new ScriptObject(FFC_Orb){};

	FFC_Orb.image[%name] = %image;
	FFC_Orb.desc[%name] = %desc;

	if(FFC_Orb.list $= "")
		FFC_Orb.list = %name;
	else
		FFC_Orb.list = FFC_Orb.list SPC %name;

	FFC_Orb.count++;
	FFC_Orb.name[FFC_Orb.count] = %name;
}

function serverCmdOrb(%cl, %style)
{
	serverCmdFFCOrb(%cl, %style);
}

function serverCmdFFCOrb(%cl, %style)
{
	if(!%cl.isAdmin)
	{
		messageClient(%cl, '', "\c5You must be an Admin to customize your Admin Orb.");
		return;
	}

	if(%style $= "")
	{
		messageClient(%cl, '', "\c6Available Admin Orbs: \c3" @ FFC_Orb.list);
		messageClient(%cl, '', "\c6Usage: \c3/orb <name> \c6or \c3/orb list");
		return;
	}

	if(%style $= "list")
	{
		messageClient(%cl, '', "\c6--- \c3FFC Admin Orb Styles \c6---");
		for(%i = 1; %i <= FFC_Orb.count; %i++)
		{
			%name = FFC_Orb.name[%i];
			messageClient(%cl, '', "\c3" @ %name @ "\c6: " @ FFC_Orb.desc[%name]);
		}
		return;
	}

	%matched = "";
	for(%i = 1; %i <= FFC_Orb.count; %i++)
	{
		if(striPos(FFC_Orb.name[%i], %style) == 0)
		{
			%matched = FFC_Orb.name[%i];
			break;
		}
	}

	if(%matched $= "")
	{
		messageClient(%cl, '', "\c5Unknown orb style '\c3" @ %style @ "\c5'. Type \c3/orb list \c5for choices.");
		return;
	}

	%image = FFC_Orb.image[%matched];
	%cl.ffcOrbStyle = %matched;
	%cl.ffcOrbImage = %image;
	messageClient(%cl, '', "\c6Admin Orb set to: \c3" @ %matched @ " \c6(" @ FFC_Orb.desc[%matched] @ ")");

	// If currently in camera / admin orb mode, update live!
	if(isObject(%cl.camera) && %cl.getControlObject() == %cl.camera)
	{
		%cl.camera.unMountImage(0);
		if(isObject(%image))
			%cl.camera.mountImage(%image, 0);
	}
}

package FFC_CoreAdminOrb
{
	function serverCmddropCameraAtPlayer(%cl)
	{
		Parent::serverCmddropCameraAtPlayer(%cl);
		if(!isObject(%camera = %cl.camera))
			return;

		%image = %cl.ffcOrbImage;
		if(%image !$= "" && isObject(%image))
		{
			%camera.unMountImage(0);
			%camera.mountImage(%image, 0);
		}
	}
};
activatePackage(FFC_CoreAdminOrb);

// Register Default Vanilla Orb
FFC_AddOrb("Default", "CameraImage", "Vanilla blue orb");


//=============================================================================
// 2. HEADS & HATS REGISTRY & COMMANDS
//=============================================================================

function FFC_AddHead(%name, %type, %image, %desc)
{
	if(!isObject(FFC_Head))
		new ScriptObject(FFC_Head){};

	if(FFC_Head.imag[%name] !$= "")
		return;

	FFC_Head.type[%name] = %type;
	FFC_Head.imag[%name] = %image;
	FFC_Head.desc[%name] = %desc;

	if(FFC_Head.list $= "")
		FFC_Head.list = %name;
	else
		FFC_Head.list = FFC_Head.list SPC %name;

	FFC_Head.count++;
	FFC_Head.name[FFC_Head.count] = %name;
}

function serverCmdHead(%cl, %arg)
{
	if(%arg $= "")
	{
		if(FFC_Head.list $= "")
			messageClient(%cl, '', "\c7No custom hats or heads are currently installed.");
		else
		{
			messageClient(%cl, '', "\c6Available Hats/Heads: \c3" @ FFC_Head.list);
			messageClient(%cl, '', "\c6Usage: \c3/head <name> \c6or \c3/head list \c6or \c3/head remove");
		}
		return;
	}

	%pl = %cl.player;
	if(!isObject(%pl))
		return;

	if(%arg $= "remove" || %arg $= "none")
	{
		%cl.ffcHead = "";
		%pl.unMountImage(1);
		%pl.unMountImage(2);
		serverCmdNormalMe(%cl);
		messageClient(%cl, '', "\c6Custom head/hat removed.");
		return;
	}

	if(%arg $= "list")
	{
		if(FFC_Head.count == 0)
		{
			messageClient(%cl, '', "\c7No custom hats or heads are currently installed.");
			return;
		}
		messageClient(%cl, '', "\c6--- \c3FFC Hats & Heads \c6---");
		for(%i = 1; %i <= FFC_Head.count; %i++)
		{
			%name = FFC_Head.name[%i];
			messageClient(%cl, '', "\c3" @ %name @ " \c7[" @ FFC_Head.type[%name] @ "]\c6: " @ FFC_Head.desc[%name]);
		}
		return;
	}

	%matched = "";
	for(%i = 1; %i <= FFC_Head.count; %i++)
	{
		if(striPos(FFC_Head.name[%i], %arg) == 0)
		{
			%matched = FFC_Head.name[%i];
			break;
		}
	}

	if(%matched $= "")
	{
		messageClient(%cl, '', "\c5Unknown head '\c3" @ %arg @ "\c5'. Type \c3/head list \c5for choices.");
		return;
	}

	if(!FFCheck("Head", %pl))
		return;

	%type = FFC_Head.type[%matched];
	%image = FFC_Head.imag[%matched];
	%cl.ffcHead = %matched;

	switch$(%type)
	{
		case "Hat":
			%pl.unMountImage(2);
			%pl.headNodes(%cl, hide, 0, 1, 1);
			%pl.mountImage(%image, 2);
		case "Head":
			%pl.unMountImage(1);
			%pl.hideNode("headSkin");
			%pl.mountImage(%image, 1);
		case "Acc":
			%pl.unMountImage(1);
			%pl.unHideNode("headSkin");
			%pl.mountImage(%image, 1);
	}
	messageClient(%cl, '', "\c6Equipped \c3" @ %matched @ "\c6.");
}


//=============================================================================
// 3. PLAYER FORMS REGISTRY & COMMANDS
//=============================================================================

function FFC_AddForm(%name, %datablock, %desc)
{
	if(!isObject(FFC_Form))
		new ScriptObject(FFC_Form){};

	FFC_Form.db[%name] = %datablock;
	FFC_Form.desc[%name] = %desc;
	$FFC::Player[%name] = %datablock;

	if(FFC_Form.list $= "")
		FFC_Form.list = %name;
	else
		FFC_Form.list = FFC_Form.list SPC %name;

	FFC_Form.count++;
	FFC_Form.name[FFC_Form.count] = %name;
}

function serverCmdForm(%cl, %arg)
{
	if(%arg $= "")
	{
		if(FFC_Form.list $= "")
			messageClient(%cl, '', "\c7No custom player forms are currently installed.");
		else
		{
			messageClient(%cl, '', "\c6Available Player Forms: \c3" @ FFC_Form.list);
			messageClient(%cl, '', "\c6Usage: \c3/form <name> \c6or \c3/form list \c6or \c3/form normal");
		}
		return;
	}

	if(%arg $= "normal" || %arg $= "none")
	{
		serverCmdNormalMe(%cl);
		return;
	}

	if(%arg $= "list")
	{
		if(FFC_Form.count == 0)
		{
			messageClient(%cl, '', "\c7No custom player forms are currently installed.");
			return;
		}
		messageClient(%cl, '', "\c6--- \c3FFC Player Forms \c6---");
		for(%i = 1; %i <= FFC_Form.count; %i++)
		{
			%name = FFC_Form.name[%i];
			messageClient(%cl, '', "\c3" @ %name @ "\c6: " @ FFC_Form.desc[%name]);
		}
		return;
	}

	%matched = "";
	for(%i = 1; %i <= FFC_Form.count; %i++)
	{
		if(striPos(FFC_Form.name[%i], %arg) == 0)
		{
			%matched = FFC_Form.name[%i];
			break;
		}
	}

	if(%matched $= "")
	{
		messageClient(%cl, '', "\c5Unknown player form '\c3" @ %arg @ "\c5'. Type \c3/form list \c5for choices.");
		return;
	}

	serverCmdTransformMe(%cl, %matched);
}
