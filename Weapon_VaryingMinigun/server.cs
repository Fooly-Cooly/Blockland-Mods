//-----------------------------------------------------------------------------
// Weapon_VaryingMinigun
// Author: Fooly Cooly
// Based on Weapon_Minigun by Space Guy & Bushido
// Created: 06/26/2014, Updated: 11/21/2026
//-----------------------------------------------------------------------------

//---Ensure base Weapon_Minigun is loaded for models, states, and datablocks
%error = ForceRequiredAddOn("Weapon_Minigun");
if(%error == $Error::AddOn_NotFound)
{
	error("ERROR: Weapon_VaryingMinigun - Required add-on Weapon_Minigun not found.");
	return;
}

//---Custom Projectiles
datablock ProjectileData(GiantBallProjectile)
{
	projectileShapeName		= "Add-Ons/Vehicle_Ball/ball.dts";
	directDamage			= 5;
	directDamageType		= $DamageType::Minigun;
	radiusDamageType		= $DamageType::Minigun;
	brickExplosionRadius	= 0;
	brickExplosionImpact	= false; // safe for builds
	brickExplosionForce  	= 20;
	brickExplosionMaxVolume	= 200;
	muzzleVelocity			= 35;
	velInheritFactor		= 0;
	armingDelay				= 5000;
	lifetime				= 8000;
	fadeDelay				= 7500;
	bounceElasticity		= 0.999;
	bounceFriction			= 0;
	isBallistic				= true;
	gravityMod				= 0.70;
	hasLight				= false;
	lightRadius				= 3.0;
	lightColor				= "0 0 0.5";
};

datablock ProjectileData(JeepProjectile : GiantBallProjectile)
{
	projectileShapeName = "Add-Ons/Vehicle_Jeep/jeep.dts";
};

datablock ProjectileData(DogProjectile : GiantBallProjectile)
{
	projectileShapeName = "Add-Ons/Script_FFC/player/animals/dog.dts";
};

datablock ProjectileData(MinifigProjectile : GiantBallProjectile)
{
	projectileShapeName = "base/data/shapes/player/m.dts";
};

//---Item and Image Datablocks
datablock ItemData(VaryingMinigunItem : MinigunItem)
{
	uiName = "Varying Minigun";
	image  = VaryingMinigunImage;
};

datablock ShapeBaseImageData(VaryingMinigunImage : MinigunImage)
{
	item = VaryingMinigunItem;
	projectile = "";
};

//---Dynamic Mode Management
function registerMiniMode(%name, %datablock)
{
	if(isObject(%datablock))
	{
		$MM::Mode[$MM::Total, 0] = %name;
		$MM::Mode[$MM::Total, 1] = %datablock;
		$MM::Total++;
	}
}

function initVaryingMiniModes()
{
	$MM::Total = 0;
	deleteVariables("$MM::Mode*");

	// Always available default modes
	registerMiniMode("Standard Bullet", minigunProjectile);
	registerMiniMode("Minifig", MinifigProjectile);

	// Add-on modes: dynamically registered only if present on server
	if(isFile("Add-Ons/Vehicle_Jeep/jeep.dts") && isObject(JeepProjectile))
		registerMiniMode("Jeep", JeepProjectile);

	if(isFile("Add-Ons/Script_FFC/player/animals/dog.dts") && isObject(DogProjectile))
		registerMiniMode("Dog", DogProjectile);

	if(isObject(DSmileyBallProjectile))
		registerMiniMode("DSmiley-Ball", DSmileyBallProjectile);

	if(isObject(bananaProjectile))
		registerMiniMode("Banana", bananaProjectile);

	if(isObject(arrowProjectile))
		registerMiniMode("Arrow", arrowProjectile);

	if(isObject(pongProjectile))
		registerMiniMode("Pong", pongProjectile);

	if(isFile("Add-Ons/Vehicle_Ball/ball.dts") && isObject(GiantBallProjectile))
		registerMiniMode("Giant-Ball", GiantBallProjectile);
}
initVaryingMiniModes();

//---Image Callbacks
function VaryingMinigunImage::onMount(%this, %obj, %slot)
{
	Parent::onMount(%this, %obj, %slot);
	%obj.playThread(0, armreadyboth);
}

function VaryingMinigunImage::onUnMount(%this, %obj, %slot)
{
	Parent::onUnMount(%this, %obj, %slot);
	%obj.playThread(0, root);
}

function VaryingMinigunImage::onFire(%this, %obj, %slot)
{
	%client = %obj.client;
	%target = isObject(%client) ? %client : %obj;

	if(%target.ProjectCnt > 49)
	{
		if(isObject(%target.VMiniProject))
			return;
		%target.ProjectCnt = 0;
	}

	%modeIdx = %target.MiniMode | 0;
	if(%modeIdx >= $MM::Total || %modeIdx < 0)
		%modeIdx = 0;

	%projectile = $MM::Mode[%modeIdx, 1];
	if(!isObject(%projectile))
		%projectile = minigunProjectile;

	// Slight recoil impulse
	%obj.setVelocity(VectorAdd(%obj.getVelocity(), VectorScale(%obj.getEyeVector(), "-0.5")));

	// Spread and velocity calculation
	%spread = 0.00185;
	%vector = %obj.getMuzzleVector(%slot);
	%objectVelocity = %obj.getVelocity();
	%vector1 = VectorScale(%vector, %projectile.muzzleVelocity);
	%vector2 = VectorScale(%objectVelocity, %projectile.velInheritFactor);
	%velocity = VectorAdd(%vector1, %vector2);

	%x = (getRandom() - 0.5) * 10 * 3.1415926 * %spread;
	%y = (getRandom() - 0.5) * 10 * 3.1415926 * %spread;
	%z = (getRandom() - 0.5) * 10 * 3.1415926 * %spread;
	%mat = MatrixCreateFromEuler(%x @ " " @ %y @ " " @ %z);
	%velocity = MatrixMulVector(%mat, %velocity);

	%p = new (%this.projectileType)()
	{
		dataBlock       = %projectile;
		initialVelocity = %velocity;
		initialPosition = %obj.getMuzzlePoint(%slot);
		sourceObject    = %obj;
		sourceSlot      = %slot;
		client          = %client;
	};
	MissionCleanup.add(%p);

	%target.VMiniProject = %p;
	%target.ProjectCnt++;
	return %p;
}

//---Server Commands
function serverCmdVMini(%cl)
{
	%pl = %cl.player;
	if(isObject(%pl))
	{
		%pl.updateArm("VaryingMinigunImage");
		%pl.mountImage("VaryingMinigunImage", 0);
	}
}

function serverCmdMiniMode(%cl, %arg)
{
	if($MM::Total <= 0)
	{
		messageClient(%cl, '', "\c5No minigun modes are currently available.");
		return;
	}

	if(%arg $= "" || %arg $= "N" || %arg $= "next")
	{
		%cl.MiniMode++;
		if(%cl.MiniMode >= $MM::Total)
			%cl.MiniMode = 0;
	}
	else if(%arg $= "P" || %arg $= "prev" || %arg $= "previous")
	{
		%cl.MiniMode--;
		if(%cl.MiniMode < 0)
			%cl.MiniMode = $MM::Total - 1;
	}
	else
	{
		// Direct mode index check e.g. /miniMode 2
		if(%arg $= (%arg | 0) && %arg >= 0 && %arg < $MM::Total)
		{
			%cl.MiniMode = %arg | 0;
		}
		else
		{
			// Direct name search e.g. /miniMode banana
			%found = -1;
			for(%i = 0; %i < $MM::Total; %i++)
			{
				if(stripos($MM::Mode[%i, 0], %arg) != -1)
				{
					%found = %i;
					break;
				}
			}
			if(%found != -1)
				%cl.MiniMode = %found;
		}
	}

	%modeName = $MM::Mode[%cl.MiniMode, 0];
	messageClient(%cl, '', "\c2Varying Minigun Mode: \c3" @ %cl.MiniMode @ "\c2. \c6" @ %modeName);
	centerPrint(%cl, "<color:55FF55>Varying Minigun:\n<color:FFFFFF>" @ %modeName @ " Mode", 2);
}

//---Package for mission start resync
package VaryingMinigunPackage
{
	function onMissionLoaded()
	{
		parent::onMissionLoaded();
		initVaryingMiniModes();
	}
};
activatePackage(VaryingMinigunPackage);
