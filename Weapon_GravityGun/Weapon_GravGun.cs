//-----------------------------------------------------------------------------
// Weapon_GravGun
// Author: Jack 'Space Guy' Coady
// Updated by Fooly Cooly
// Created: 09/14/2008, Updated: 11/21/2026
//-----------------------------------------------------------------------------

//---Particles & Emitters
datablock ParticleData(grGunParticle : printGunParticle)
{
	colors[0] = "0.9 0.2 0.0 0.9";
	colors[1] = "0.9 0.2 0.0 0.0";
};

datablock ParticleData(grGunParticle2 : grGunParticle)
{
	colors[0]       = "0.9 0.2 0.0 0.9";
	colors[1]       = "0.9 0.2 0.0 0.0";
	sizes[0]        = 0.1;
	sizes[1]        = 0.1;
	dragCoefficient = 0;
	lifetimeMS      = 500;
};

datablock ParticleEmitterData(grGunEmitter : printGunEmitter)
{
	particles = grGunParticle;
};

datablock ParticleEmitterData(grGunEmitter2 : printGunEmitter)
{
	particles = grGunParticle2;
};

datablock ParticleEmitterData(grGunExplosionEmitter)
{
	ejectionPeriodMS = 3;
	periodVarianceMS = 0;
	ejectionVelocity = 1.0;
	velocityVariance = 1.0;
	ejectionOffset   = 0.0;
	thetaMin         = 0;
	thetaMax         = 90;
	phiReferenceVel  = 0;
	phiVariance      = 360;
	overrideAdvance  = false;
	particles        = grGunParticle2;
};

//---Explosions
datablock ExplosionData(grGunExplosion)
{
	lifeTimeMS      = 3;
	particleEmitter = grGunExplosionEmitter;
	particleDensity = 5;
	particleRadius  = 0.2;
	emitter[0]      = "";
	faceViewer      = true;
	explosionScale  = "1 1 1";
	shakeCamera     = false;

	lightStartRadius = 0;
	lightEndRadius   = 0;
	lightStartColor  = "0 0 0";
	lightEndColor    = "0 0 0";
};

datablock ExplosionData(grGunExplosion2 : grGunExplosion)
{
	impulseRadius = 2;
	impulseForce  = 8000;
};

//---Projectiles
datablock ProjectileData(grGunProjectile)
{
	muzzleVelocity  = 145;
	fadeDelay       = 3500;
	lifetime        = 100;
	explosion       = grGunExplosion;
	particleEmitter = "";
	impactImpulse   = 0;
	verticalImpulse = 0;
	noProjectileHit = 1;
};

datablock ProjectileData(grGunBlastProjectile)
{
	muzzleVelocity  = 80;
	fadeDelay       = 3500;
	lifetime        = 350;
	explosion       = grGunExplosion2;
	particleEmitter = grGunExplosionEmitter;
	explodeOnDeath  = 1;
	impactImpulse   = 4000;
	verticalImpulse = 4000;
	uiName          = "Gravity Gun Push";
	noProjectileHit = 1;
};

//---Weapon Image
datablock ShapeBaseImageData(grGunImage : printGunImage)
{
	colorShiftColor = "0.2 0.2 0.2 1.000";
	item            = grGunItem;
	projectile      = grGunProjectile;
	altProjectile   = grGunBlastProjectile;
	gravFunc        = "GrGunAltFire";
	isGravGun       = 1;
	projectileType  = Projectile;

	// States
	stateName[0]                     = "Activate";
	stateTimeoutValue[0]             = 0.15;
	stateTransitionOnTimeout[0]      = "Ready";
	stateSound[0]                    = sprayActivateSound;

	stateName[1]                     = "Ready";
	stateTransitionOnTriggerDown[1]  = "Fire";
	stateAllowImageChange[1]         = true;
	stateSequence[1]                 = "Ready";

	stateName[2]                     = "Fire";
	stateTransitionOnTimeout[2]      = "Reload";
	stateTimeoutValue[2]             = 0.2;
	stateTransitionOnAmmo[2]         = "GravLoop";
	stateFire[2]                     = true;
	stateAllowImageChange[2]         = false;
	stateSequence[2]                 = "Fire";
	stateScript[2]                   = "onFire";
	stateWaitForTimeout[2]           = true;
	stateEmitter[2]                  = "grGunEmitter";
	stateEmitterTime[2]              = 0.15;
	stateEmitterNode[2]              = "muzzleNode";
	stateSound[2]                    = printFireSound;
	stateEjectShell[2]               = false;

	stateName[3]                     = "Reload";
	stateTransitionOnTrigger[3]      = "Ready";
	stateSequence[3]                 = "Ready";

	stateName[4]                     = "GravLoop";
	stateEmitter[4]                  = grGunEmitter2;
	stateEmitterTime[4]              = 0.01;
	stateEmitterNode[4]              = "muzzleNode";
	stateTransitionOnTimeout[4]      = "GravLoop";
	stateTransitionOnTriggerUp[4]    = "Cancel";
	stateTransitionOnNoAmmo[4]       = "Cancel2";
	stateTimeoutValue[4]             = 0.01;
	stateScript[4]                   = "onGrav";
	stateSequence[4]                 = "Ready";

	stateName[5]                     = "Cancel";
	stateScript[5]                   = "onCancel";
	stateTimeoutValue[5]             = 0.1;
	stateTransitionOnTimeout[5]      = "Ready";

	stateName[6]                     = "Cancel2";
	stateScript[6]                   = "onCancel";
	stateTimeoutValue[6]             = 0.5;
	stateTransitionOnTimeout[6]      = "Ready";
	stateTransitionOnTriggerUp[6]    = "Ready";
};

//---Item
datablock ItemData(GrGunItem)
{
	category  = "Weapon";
	className = "Weapon";

	shapeFile       = "base/data/shapes/printgun.dts";
	rotate          = false;
	mass            = 1;
	density         = 0.2;
	elasticity      = 0.2;
	friction        = 0.6;
	emap            = true;

	uiName          = "Gravity Gun";
	iconName        = "base/client/ui/itemIcons/printer";
	doColorShift    = true;
	colorShiftColor = "0.25 0.25 0.25 1.000";

	image   = grGunImage;
	canDrop = true;
};

//---Callbacks
function grGunImage::onMount(%this, %obj, %slot)
{
	%obj.setImageAmmo(0, 0);
}

function grGunProjectile::onCollision(%this, %obj, %col, %fade, %pos, %normal)
{
	if(!miniGameCanDamage(%obj, %col))
		return;

	%isVehicle = (strStr(strLwr(%col.getClassName()), "vehicle") != -1);
	%isBot     = (%col.getClassName() $= "AIPlayer");

	if(!%isVehicle && !%isBot)
		return;

	if(%col.isHeld)
		return;

	// Check minigame ownership on spawnbrick if applicable
	if(isObject(%col.spawnbrick))
	{
		%brickGroup = %col.spawnbrick.getGroup();
		if(isObject(%brickGroup) && isObject(%brickGroup.client))
		{
			if(isObject(%obj.client) && %brickGroup.client.minigame !$= %obj.client.minigame)
				return;
		}
	}

	%player = isObject(%obj.client.player) ? %obj.client.player : %obj.sourceObject;
	if(!isObject(%player))
		return;

	%player.gravObj = %col;
	%col.holder = %player;
	%col.lastPos = %col.getPosition();
	%col.lastPos2 = %col.getPosition();
	%col.lastRot = "0 0 0";
	%col.disableMove = 1;
	%player.setImageAmmo(0, 1);
}

function grGunImage::onCancel(%this, %obj, %slot)
{
	if(!isObject(%obj.gravObj))
		return;

	// Calculate fling velocity from recent movement
	%delta = VectorSub(%obj.gravObj.getPosition(), %obj.gravObj.lastPos2);
	%obj.gravObj.setVelocity(VectorScale(%delta, 5));

	%obj.gravObj.disableMove = 0;
	%obj.gravObj.isHeld = 0;
	cancel(%obj.gravObj.gravSched);
	%obj.gravObj.gravSched = %obj.gravObj.schedule(3000, gravHold);
	%obj.gravObj = "";
	%obj.setImageAmmo(0, 0);
}

function grGunImage::onUnMount(%this, %obj, %slot)
{
	if(isObject(%obj.gravObj))
	{
		%obj.gravObj.disableMove = 0;
		%obj.gravObj.isHeld = 0;
		cancel(%obj.gravObj.gravSched);
		%obj.gravObj.gravSched = %obj.gravObj.schedule(3000, gravHold);
		%obj.gravObj.holder = "";
		%obj.gravObj = "";
	}
	%obj.setImageAmmo(0, 0);
}

function grGunImage::onGrav(%this, %obj, %slot)
{
	%obj.setImageTrigger(0, 1);
	if(!isObject(%obj.gravObj) || isMountedTo(%obj, %obj.gravObj))
	{
		%obj.setImageTrigger(0, 0);
		%obj.setImageAmmo(0, 0);
		return;
	}

	%mouseVec = %obj.getMuzzleVector(0);
	%cameraPoint = %obj.getEyePoint();

	// Balanced holding distance based on object mass
	%mass = %obj.gravObj.getDatablock().mass;
	%selectRange = mClamp(5.0 + (%mass / 150), 4.5, 9.0);
	%rangeEnd = VectorAdd(%cameraPoint, VectorScale(%mouseVec, %selectRange));

	// Raycast against walls and obstacles
	%searchMasks = $TypeMasks::VehicleObjectType | $TypeMasks::FXBrickObjectType |
	               $TypeMasks::InteriorObjectType | $TypeMasks::StaticObjectType |
	               $TypeMasks::TerrainObjectType;

	%scanTarg = ContainerRayCast(%cameraPoint, %rangeEnd, %searchMasks, %obj.gravObj);
	if(!isObject(firstWord(%scanTarg)))
	{
		%pos = %rangeEnd;
	}
	else
	{
		%hitPos = posFromRaycast(%scanTarg);
		%sub = VectorSub(%hitPos, %cameraPoint);
		%len = VectorLen(%sub);
		%nom = VectorNormalize(%sub);

		// Smooth back-off from wall surface
		%holdDist = mClamp(%len - 1.5, 2.5, %selectRange);
		%pos = VectorAdd(%cameraPoint, VectorScale(%nom, %holdDist));
	}

	%obj.gravObj.holder = %obj;
	%obj.gravObj.isHeld = 1;
	%obj.gravObj.lastPos2 = %obj.gravObj.lastPos;
	%obj.gravObj.lastPos = %obj.gravObj.getPosition();

	// Smooth slow majestic float rotation
	%rot = eulerToMatrix(%obj.gravObj.lastRot);
	%obj.gravObj.setTransform(%pos SPC %rot);
	%obj.gravObj.lastRot = VectorAdd(%obj.gravObj.lastRot, "0 0 0.035");
	%obj.gravObj.setVelocity("0 0 0");
}

function GrGunAltFire(%this, %player, %slot, %trigger)
{
	if(isObject(%player.gravObj))
	{
		%player.setImageTrigger(0, 0);
		%player.setImageAmmo(0, 0);

		%mouseVec = %player.getMuzzleVector(0);
		%mass = %player.gravObj.getDatablock().mass;

		// Balanced launch speed: 35-45 for heavy vehicles, 70-90 for light bots/props
		%speed = mClamp(25 + (2500 / (%mass + 30)), 35, 90);
		%vel = VectorScale(%mouseVec, %speed);

		%player.gravObj.setVelocity(%vel);
		%player.gravObj.disableMove = 0;
		%player.gravObj.isHeld = 0;
		cancel(%player.gravObj.gravSched);
		%player.gravObj.gravSched = %player.gravObj.schedule(3000, gravHold);
		%player.gravObj = "";
	}
	else
	{
		%obj = %player;
		%projectile = %obj.getMountedImage(0).altProjectile;
		if(!isObject(%projectile))
			return;

		%vector = %obj.getEyeVector();
		%objectVelocity = %obj.getVelocity();
		%vector1 = VectorScale(%vector, %projectile.muzzleVelocity);
		%vector2 = VectorScale(%objectVelocity, %projectile.velInheritFactor);
		%velocity = VectorAdd(%vector1, %vector2);

		%p = new Projectile()
		{
			dataBlock       = %projectile;
			initialVelocity = %velocity;
			initialPosition = %obj.getMuzzlePoint(0);
			sourceObject    = %obj;
			sourceSlot      = %slot;
			client          = %obj.client;
		};
		MissionCleanup.add(%p);
	}
}

function grGunBlastProjectile::onCollision(%this, %obj, %col, %fade, %pos, %normal)
{
	if(!miniGameCanDamage(%obj, %col))
		return;

	%mouseVec = VectorNormalize(%obj.initialVelocity);
	%isVehicle = (strStr(strLwr(%col.getClassName()), "vehicle") != -1);
	%isBot     = (%col.getClassName() $= "AIPlayer");

	if(%isVehicle || %isBot)
	{
		%mass = %col.getDatablock().mass;
		%speed = mClamp(20 + (2000 / (%mass + 30)), 25, 75);
		%col.setVelocity(VectorScale(%mouseVec, %speed));

		if(%col.isHeld)
		{
			%col.isHeld = 0;
			if(isObject(%col.holder))
			{
				if(%col.holder.gravObj == %col)
					%col.holder.setImageAmmo(0, 0);
				%col.holder.gravObj = "";
			}
			%col.holder = %obj.sourceObject;
			cancel(%col.gravSched);
			%col.gravSched = %col.schedule(3000, gravHold);
			%col.disableMove = 0;
		}
	}
}
