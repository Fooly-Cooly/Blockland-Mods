//-----------------------------------------------------------------------------
// Item_Parachute
// Original script by Pandan-MtnDew and Aloshi
// Organized/optimized by Fooly Cooly 7/8/2014, updated 11/22/2026
//-----------------------------------------------------------------------------

//---Ensure Item_Skis is loaded for vehicle physics, skiVehicle.dts, and tumble()
%error = ForceRequiredAddOn("Item_Skis");
if(%error == $Error::AddOn_NotFound)
{
	error("Item_Parachute - Required add-on Item_Skis not found.");
}

datablock AudioProfile(parachuteOpenSound)
{
	filename    = "./content/open.ogg";
	description = AudioClose3d;
	preload     = true;
};

datablock AudioProfile(parachuteLoopSound)
{
	filename    = "./content/loop.ogg";
	description = AudioCloseLooping3d;
	preload     = true;
};

datablock ItemData(parachuteItem)
{
	category	= "Item";
	equipment	= true;
	shapeFile	= "./content/parapack.dts";
	mass		= 1;
	density		= 0.2;
	elasticity	= 0.2;
	friction	= 0.6;
	emap		= true;
	uiName		= "Parachute";
	iconName	= "./content/parachute";
	doColorShift= false;
	image		= paraPackImage;
	canDrop		= true;
};

datablock ShapeBaseImageData(paraPackImage)
{
	shapeFile			= "./content/parapack.dts";
	emap				= true;
	mountPoint			= 0;
	offset				= "0.127 0.173 -0.835";
	rotation			= eulerToMatrix("0 0 0");
	eyeOffset			= "0.127 0.173 -0.835";
	eyeRotation			= eulerToMatrix("0 0 0");
	correctMuzzleVector	= false;
	className			= "WeaponImage";
	item				= parachuteItem;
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

datablock ShapeBaseImageData(parachuteImage)
{
	shapeFile	= "./content/parachute.dts";
	emap		= true;
	mountPoint	= 2;
	offset		= "0.65 1 -1.1";
	rotation	= eulerToMatrix("0 0 0");
	eyeOffset	= "0.65 1 5.1";
	eyeRotation	= eulerToMatrix("0 0 0");
	doColorShift= false;
	isParachute	= true;
};

datablock WheeledVehicleData(parachuteVehicle)
{
	category			= "Vehicles";
	shapeFile			= "Add-ons/Item_Skis/skiVehicle.dts";
	doSimpleDismount	= true;
	emap				= true;
	
	//--Damage
	maxDamage			= 1.0;
	destroyedLevel		= 0.5;
	maxSteeringAngle	= 0.885;

	//--Camera
	cameraRoll		= true;		// Roll the camera with the vehicle?
	cameraMaxDist	= 11;		// Far distance from vehicle
	cameraOffset	= 6.8;		// Vertical offset from camera mount point
	cameraLag		= 0.0;		// Velocity lag of camera
	cameraDecay		= 1.75;		// Decay per sec. rate of velocity lag
	cameraTilt		= 0.3201;	// Tilt adjustment for camera: ~20 degrees down
	lookUpLimit		= 0.5;		// Prevents looking up at 0.5
	lookDownLimit	= 0.5;		// Prevents looking down at 0.5
	
	//--Movement
	forwardThrust	= 5000;
	reverseThrust	= 5000;
	lift			= 0;
	maxForwardVel	= 40;
	maxReverseVel	= 0;
	rollForce		= 15000;
	yawForce		= 60000;
	pitchForce		= 60000;
	rotationalDrag	= 100;
	
	//--Advanced Steering
	steeringAutoReturn			= true;
	steeringAutoReturnRate		= 10000;
	steeringAutoReturnMaxSpeed	= 10000;
	steeringUseStrafeSteering	= true;
	steeringStrafeSteeringRate	= 0.1;
	
	//--Physics
	mass			= 90;
	density			= 0.5;
	massCenter		= "0.0 0.0 0.5"; 
	massBox			= "1.5 1.5 1.5";
	drag			= 450;
	bodyFriction	= 0.9;
	bodyRestitution	= 0.9;
	minImpactSpeed	= 1;
	softImpactSpeed	= 3;
	hardImpactSpeed	= 10;
	integration 	= 10;
	collisionTol	= 0.1;
	contactTol		= 0.1;

	//--Sounds
	softImpactSound	= Impact1ASound;
	hardImpactSound	= Impact1BSound;
};

function paraPackImage::onMount(%this, %obj)
{
	if(%obj.getMountedImage(2).isParachute)
		return %obj.unmountImage(0);

	%obj.hideNode("cape");
	%obj.hideNode("pack");
	%obj.hideNode("quiver");
	%obj.hideNode("tank");
	%obj.hideNode("armor");
	%obj.hideNode("bucket");
}

function paraPackImage::onUnMount(%this, %obj)
{
	if(!%obj.isMounted() && isObject(%obj.client))
		%obj.client.applyBodyParts();
}

function paraPackImage::onFire(%this, %obj, %slot)
{
	if(%obj.isMounted())
		%obj.unMount();

	%cl = %obj.client;
	%pos = %obj.getTransform();
	%rot = getWords(%pos, 3, 6);
	%pos = getWords(%pos, 0, 2);
	%vel = %obj.getVelocity();

	%para = new WheeledVehicle()
	{
		dataBlock = parachuteVehicle;
		client    = %cl;
	};
	%para.setVelocity(%vel);
	%para.setTransform(%pos SPC %rot);

	serverPlay3D(parachuteOpenSound, %obj.getPosition());
	%obj.mountImage(parachuteImage, 2);
	%para.mountObject(%obj, 0);
	%para.playAudio(0, parachuteLoopSound);

	if(isObject(%cl))
		commandToClient(%cl, 'setScrollMode', -1);
}

function parachuteVehicle::onImpact(%this, %obj, %slot, %pos, %vel)
{
	%drv = %obj.getMountedObject(%slot);
	if(!isObject(%drv))
		return;

	%drv.unMount();
	if(%vel > 4 && isFunction("tumble"))
		tumble(%drv, 500);
}

function parachuteVehicle::onCollision(%this, %obj, %col, %pos, %vel)
{
	if(%vel > 3 && %col.getClassName() $= "Player" && isFunction("tumble"))
		tumble(%col, 500);
}

function parachuteVehicle::onDriverLeave(%this, %obj, %drv)
{
	if(isObject(%drv))
	{
		%drv.unmountImage(2);
		if(isObject(%drv.client))
			%drv.client.applyBodyParts();
	}

	%obj.stopAudio(0);
	%obj.setTransform("0 0 -9999");
	%obj.schedule(10, delete);
}
