//-----------------------------------------------------------------------------
// Weapon_Banana
// Copyright (c) SolarFlare Productions, Inc.
// Aloshi - portions of the weapon stick code I used (edited)
// Rotondo - the pickup code (removed)
// Fooly Cooly - rewrote nearly everything 10/14/2014, updated 11/21/2026
//-----------------------------------------------------------------------------

//---Ensure Item_Skis is loaded for tumble() support
%error = ForceRequiredAddOn("Item_Skis");
if(%error == $Error::AddOn_NotFound)
{
	error("Weapon_Banana - Required add-on Item_Skis not found.");
}

//---Sound Fallbacks
if(!isObject(slowImpactSound))
{
	datablock AudioProfile(slowImpactSound)
	{
		filename    = "base/data/sound/slowimpact.wav";
		description = AudioClose3d;
		preload     = false;
	};
}

datablock AudioProfile(bananaTripSound)
{
	filename    = "./content/trip.wav";
	description = AudioClose3d;
	preload     = false;
};

//---Datablocks
datablock ProjectileData(bananaProjectile)
{
	projectileShapeName		= "./content/banana_peel.dts";
	directDamage			= 0;
	impactImpulse			= 0;
	verticalImpulse			= 0;
	
	brickExplosionRadius	= 0;
	brickExplosionForce		= 20;
	brickExplosionMaxVolume	= 200;
	brickExplosionImpact	= false; //destroy brick if hit directly?
	
	muzzleVelocity			= 30;
	velInheritFactor		= 0;
	explodeOnDeath			= true;
	armingDelay				= 0;
	lifetime				= 1200;
	fadeDelay				= 1000;
	bounceElasticity		= 0.5;
	bounceFriction			= 0.3;
	isBallistic				= true;
	gravityMod				= 1;
	hasLight				= false;
	lightRadius				= 3.0;
	lightColor				= "0 0 0.5";
};

AddDamageType("bananaDirect", '<bitmap:Add-Ons/Weapon_Banana/content/banana> %1', '%2 <bitmap:Add-Ons/Weapon_Banana/content/banana> %1', 1, 1);

datablock StaticShapeData(BananaStick)
{
	shapeFile = "./content/banana_peel.dts";
};

datablock ItemData(bananaItem : spearItem)
{
	shapeFile	= "./content/banana.dts";
	iconName	= "./content/banana";
	uiName		= "Banana";
	image		= bananaImage;
	doColorShift= false;
	canDrop		= true;
};

datablock ShapeBaseImageData(bananaImage : spearImage)
{
	shapeFile	= "./content/banana.dts";
	projectile	= bananaProjectile;
	item		= bananaItem;
	doColorShift= false;

	stateTransitionOnTimeout[5]	= "Done";
	stateTimeoutValue[5]		= 0.3;

	stateName[6]				= "Done";
	stateTimeoutValue[6]		= 0.1;
	stateTransitionOnTimeout[6]	= "Ready";
	stateScript[6]				= "onDone";
	stateAllowImageChange[6]	= false;
};

if (!isObject(BananaGroup))
	new SimGroup(BananaGroup);

//---Server Preferences
if($Pref::Server::Banana::MinigameOnly $= "")
	$Pref::Server::Banana::MinigameOnly = false;

//---State Functions
function bananaImage::onCharge(%this, %obj, %slot)
{
	//---Can't use if not in minigame when restriction is enabled
	if($Pref::Server::Banana::MinigameOnly && isObject(%obj.client))
	{
		if(!isObject(%obj.client.minigame))
		{
			serverCmdDropTool(%obj.client, %obj.currTool);
			centerPrint(%obj.client, "You may not use the banana unless you are in a minigame.", 2, 2);
			%obj.playthread(2, root);
			return;
		}
	}

	%obj.playthread(2, spearReady);
}

function bananaImage::onAbortCharge(%this, %obj, %slot)
{
	%obj.playthread(2, root);
}

function bananaImage::onFire(%this, %obj, %slot)
{
	Parent::onFire(%this, %obj, %slot);
	%obj.playthread(2, spearThrow);

	%currTool = %obj.currTool;
	%obj.tool[%currTool] = 0;
	%obj.weaponCount--;

	if(isObject(%client = %obj.client))
		messageClient(%client, 'MsgItemPickup', '', %currTool, 0);
}

function bananaImage::onDone(%this, %obj, %slot)
{
	%obj.unMountImage(%slot);
}

//---Banana Placement
function bananaProjectile::onCollision(%this, %obj, %col, %fade, %pos, %normal)
{
	%obj.hitNormal = %normal;
	%obj.hitPos = %pos;

	// If hitting a wall or steep surface, stick/splat immediately
	if(mAbs(getWord(%normal, 2)) < 0.7)
	{
		%obj.explode();
		return;
	}

	Parent::onCollision(%this, %obj, %col, %fade, %pos, %normal);
}

function bananaProjectile::onExplode(%this, %obj, %pos)
{
	%normal = %obj.hitNormal;
	if(%normal $= "")
	{
		%mask = $TypeMasks::FxBrickObjectType | $TypeMasks::TerrainObjectType | $TypeMasks::InteriorObjectType | $TypeMasks::StaticShapeObjectType;
		%vel = %obj.getVelocity();
		if(vectorLen(%vel) > 0.01)
			%end = vectorAdd(%pos, vectorScale(vectorNormalize(%vel), 0.5));
		else
			%end = vectorAdd(%pos, "0 0 -1");
		%ray = containerRayCast(%pos, %end, %mask, %obj);
		if(%ray)
			%normal = getWords(%ray, 4, 6);
		else
			%normal = "0 0 1";
	}

	%normal = vectorNormalize(%normal);
	%nx = getWord(%normal, 0);
	%ny = getWord(%normal, 1);
	%nz = getWord(%normal, 2);
	%lenXY = mSqrt(%nx * %nx + %ny * %ny);

	if(%lenXY < 0.001)
	{
		if(%nz > 0)
			%rot = "0 0 1 " @ getRandom(0, 360);
		else
			%rot = "1 0 0 180";
	}
	else
	{
		%ax = %ny / %lenXY;
		%ay = (-1 * %nx) / %lenXY;
		%az = 0;
		%angleRad = mAtan(%lenXY, %nz);
		%angleDeg = %angleRad * 57.2957795;
		%rot = %ax SPC %ay SPC %az SPC %angleDeg;
	}

	%ssPos = vectorAdd(%pos, vectorScale(%normal, 0.005));
	%ss = new StaticShape()
	{
		position = %ssPos;
		datablock = BananaStick;
		scale = "1 1 1";
		rotation = %rot;
	};
	%t = new Trigger()
	{
		datablock = TripTrigger;
		position = %pos;
		polyhedron = "-0.5 0.5 0.0 1.0 0.0 0.0 0.0 -1.0 0.0 0.0 0.0 1.0";
		scale = "1.5 1.5 1.5";
		rotation = "1 0 0 0";
	};
	%t.bananaObject = %ss;
	MissionCleanup.add(%t);
	MissionCleanup.add(%ss);
	BananaGroup.add(%t);
	serverPlay3D(slowImpactSound, %pos);
}

//---Trigger Handling
datablock TriggerData(TripTrigger)
{
   tickPeriodMS = 100;
};

function TripTrigger::onEnterTrigger(%this, %trigger, %obj)
{
	if(%trigger.tripped)
		return;

	if(!(%obj.getType() & $TypeMasks::PlayerObjectType))
		return;

	if(%obj.getState() $= "Dead")
		return;

	%trigger.tripped = true;
	%obj.playAudio(0, bananaTripSound);
	if(isFunction("tumble"))
		tumble(%obj, 5000); // Tumbles player
	%obj.setWhiteOut(0.25);

	if(isObject(%trigger.bananaObject))
		%trigger.bananaObject.delete();

	%trigger.schedule(10, delete);
}

//---Clean Up
function serverCmdClearBananas(%cl)
{
	if(!%cl.isAdmin)
		return;

	%count = BananaGroup.getCount();
	if(!%count)
	{
		messageClient(%cl, '', '\c5There are no bananas to clear.');
		return;
	}

	for(%i = 0; %i < %count; %i++)
	{
		%obj = BananaGroup.getObject(%i);
		if(isObject(%obj.bananaObject))
			%obj.bananaObject.schedule(100, delete);
		%obj.schedule(100, delete);
	}
	messageAll('MsgClearBricks', '\c3%1\c0 cleared all bananas (%2).', %cl.name, %count);
}

package bananaPackage
{
	function destroyServer()
	{
		if(isObject(BananaGroup))
			BananaGroup.delete();
		parent::destroyServer();
	}
};
activatePackage(bananaPackage);
