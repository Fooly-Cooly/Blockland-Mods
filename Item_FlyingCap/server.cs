//-----------------------------------------------------------------------------
// Item_FlyingCap
// Original script by -=REDco=-Captain (based on rocket skis by muffinmix)
// Model by -=REDco=-Captain, contributions by Aloshi
// Re-packaged for v9 8/8/08, organized/optimized by Fooly Cooly 7/8/2014, updated 11/22/2026
//-----------------------------------------------------------------------------

//---Ensure Item_Skis is loaded for vehicle physics, skivehicle.dts, and nothingtire
%error = ForceRequiredAddOn("Item_Skis");
if(%error == $Error::AddOn_NotFound)
{
	error("Item_FlyingCap - Required add-on Item_Skis not found.");
}

datablock ItemData(FlyingCapItem)
{
	category	= "Item";
	equipment	= true;
	shapeFile	= "./content/cap.dts";
	mass		= 1;
	density		= 0.2;
	elasticity	= 0.2;
	friction	= 0.6;
	emap		= true;
	uiName		= "Flying Cap";
	iconName	= "./content/flyingcap";
	doColorShift= false;
	image		= FlyingCapWeaponImage;
	canDrop		= true;
};

datablock AudioProfile(hereWeGoSound)
{
	filename	= "./content/herewego.wav";
	description	= AudioClose3d;
	preload		= true;
};

datablock ShapeBaseImageData(FlyingCapWeaponImage)
{
	shapeFile			= "./content/cap.dts";
	emap				= true;
	mountPoint			= 0;
	offset				= "0 .35 .1";
	rotation			= eulerToMatrix("0 90 0");
	eyeOffset			= ".50 .55 -.45";
	eyeRotation			= eulerToMatrix("0 90 0");
	correctMuzzleVector	= false;
	className			= "WeaponImage";
	item				= FlyingCapItem;
	melee				= true;
	armReady			= true;
	doColorShift		= false;

	// Initial start up state
	stateName[0]					= "Activate";
	stateTimeoutValue[0]			= 0.5;
	stateTransitionOnTimeout[0]		= "Ready";

	stateName[1]					= "Ready";
	stateTransitionOnTriggerDown[1]	= "Fire";
	stateAllowImageChange[1]		= true;

	stateName[2]					= "Fire";
	stateTransitionOnTriggerUp[2]	= "Ready";
	stateScript[2]					= "onFire";
};

datablock ShapeBaseImageData(FlyingCapImage)
{
	shapeFile	= "./content/cap.dts";
	emap		= true;
	mountPoint	= $HeadSlot;
	eyeOffset	= "0 0 5";
	rotation	= eulerToMatrix("0 0 0");
	scale		= "3 3 3";
	offset		= "0.0095 0.047 .325";
	doColorShift= false;
};

datablock WheeledVehicleSpring(FlyingCapSpring)
{
	length			= 0.2;            // Suspension travel
	force			= 195;	//3000;   // Spring force
	damping			= 60;	//600;    // Spring damping
	antiSwayForce	= 0;	//3;      // Lateral anti-sway force
};

datablock WheeledVehicleData(FlyingCapVehicle)
{
	//tagged fields
	doSimpleDismount= true;	//just unmount the player, dont look for a free space
	category		= "Vehicles";
	shapeFile		= "Add-Ons/Item_Skis/skivehicle.dts";
	emap			= true;
	maxDamage		= 1.0;
	destroyedLevel	= 0.5;
	maxSteeringAngle= 1.0;

	// 3rd person camera settings
	cameraRoll		= false; //Roll the camera with the vehicle?
	cameraMaxDist	= 11;    //Far distance from vehicle
	cameraOffset	= 6.8;   //Vertical offset from camera mount point
	cameraLag		= 0.0;   //Velocity lag of camera
	cameraDecay		= 1.75;  //Decay per sec. rate of velocity lag
	cameraTilt		= 0.3201;//tilt adjustment for camera: ~20 degrees down

	// Rigid Body
	mass			= 100;
	density			= 7;
	massCenter		= "0.0 0.0 0.5";	// Center of mass for rigid body
	massBox			= "1.5 1.5 1.5";	// Size of box used for moment of inertia,
	drag			= 5.0;				// Drag coefficient
	bodyFriction	= 0.5;
	bodyRestitution	= 0.0;				// The bounce effect.
	minImpactSpeed	= 3;				// Impacts over this invoke the script callback
	integration		= 10;				// Physics integration: TickSec/Rate
	collisionTol	= 0.1;				// Collision distance tolerance
	contactTol		= 0.01;				// Contact velocity tolerance

	isSled			= false; 
	defaultTire		= nothingtire;
	defaultSpring	= FlyingCapSpring;
	numWheels		= 4;
	
	// Engine
	engineTorque			= 4000;	// Engine power
	engineBrake				= 2040;	// Braking when throttle is 0
	brakeTorque				= 4040;	// When brakes are applied
	maxWheelSpeed			= 40;	// Engine scale by current speed / max speed
	forwardThrust			= 5000;
	reverseThrust			= 5000;
	lift					= 100;
	maxForwardVel			= 50;
	maxReverseVel			= 15;
	horizontalSurfaceForce	= 130;
	verticalSurfaceForce	= 130;
	rollForce				= 400;
	yawForce				= 600;
	pitchForce				= 600;
	rotationalDrag			= 1.5;
	stallSpeed				= 0;
	jumpForce				= 100;

	// Energy
	maxEnergy		= 100;
	jetForce		= 3000;
	minJetEnergy	= 30;
	jetEnergyDrain	= 2;
	steeringUseStrafeSteering = false;
};

function FlyingCapWeaponImage::onFire(%this, %obj, %slot)
{
	if(%obj.isMounted())
	{
		%veh = %obj.getObjectMount().dataBlock;
		switch$(%veh)
		{
			case "FlyingCapVehicle": %obj.unMount();				
			default:
				if(isObject(%obj.client))
					centerPrint(%obj.client, "\c4Can\'t use the Flying Cap right now.", 2);
		}
	}
	else if(vectorLen(%obj.getVelocity()) <= 50)
	{
		for(%i = 0; $accent[%i] !$= ""; %i++)
			%obj.hideNode($accent[%i]);
		for(%i = 0; $hat[%i] !$= ""; %i++)
			%obj.hideNode($hat[%i]);

		if(isObject(%obj.client))
			commandToClient(%obj.client, 'setScrollMode', -1);

		%obj.unMountImage(%slot);
		%obj.mountFlyingCap();
		fixArmReady(%obj);
		%obj.playThread(0, crouch);
		%obj.playAudio(1, hereWeGoSound);
		%obj.mountImage(FlyingCapImage, 2);
	}
	else
	{
		if(isObject(%obj.client))
			centerPrint(%obj.client, "\c4Can\'t use the Flying Cap while moving.", 2);
	}
}

function FlyingCapItem::onUse(%this, %obj, %slot)
{
	parent::onUse(%this, %obj, %slot);
}

function Player::mountFlyingCap(%obj)
{
	%cl  = %obj.client;
	%pos = %obj.getTransform();
	%rot = getWords(%pos, 3, 8);
	%pos = getWords(%pos, 0, 2);
	%pos = vectorAdd(%pos, "0 0 0.3");
	%vel = %obj.getVelocity();
	%cap = new WheeledVehicle()
	{
		dataBlock = FlyingCapVehicle;
		client = %cl;
		initialPosition = %pos;
	};
	%cap.setVelocity(%vel);
	%cap.setTransform(%pos SPC %rot);
	%cap.schedule(250, mountObject, %obj, 0);
}

function FlyingCapVehicle::onDriverLeave(%this, %obj, %player)
{
	if(isObject(%player))
	{
		%player.playThread(3, root);
		%player.unmountImage(2);
		if(isObject(%player.client))
			%player.client.applyBodyParts();
		else if(isObject(%obj.client))
			%obj.client.applyBodyParts();
	}

	if(isObject(%obj))
	{
		%obj.setTransform("0 0 -9999");
		%obj.schedule(10, delete);
	}
}
