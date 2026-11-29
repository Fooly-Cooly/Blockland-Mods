//-----------------------------------------------------------------------------
// Weapon_GravityGun
// Author: Jack 'Space Guy' Coady
// Updated by Fooly Cooly
// Created: 09/14/2008, Updated: 11/21/2026
//-----------------------------------------------------------------------------

// General Alt Trigger code + physics gun functions
// The Tank's trigger code messes up these weapons, so if installed, the Tank must be executed before PhysicsGunPackage.
if(isFile("Add-Ons/Vehicle_Tank.zip") || isFile("Add-Ons/Vehicle_Tank/server.cs"))
{
	%error = ForceRequiredAddOn("Vehicle_Tank");
	if(%error == $Error::AddOn_Disabled)
	{
		if(isObject(TankVehicle))
			TankVehicle.uiName = "";
		if(isObject(tankShellProjectile))
			tankShellProjectile.uiName = "";
	}
}

// Basic package code for physics weapons.
// Overwrites the basic jet trigger (slot 4) when holding a physics gun.
AddDamageType("ThrowCar", '<bitmap:base/client/ui/ci/generic> <bitmap:base/client/ui/ci/car> %1', '%2 <bitmap:base/client/ui/ci/generic> <bitmap:base/client/ui/ci/car> %1');

package PhysicsGunPackage
{
	function Armor::onTrigger(%this, %player, %slot, %trigger)
	{
		if(%trigger != 1 || %slot != 4 || !%player.getMountedImage(0).isGravGun)
		{
			Parent::onTrigger(%this, %player, %slot, %trigger);
			return;
		}

		call(%player.getMountedImage(0).gravFunc, %this, %player, %slot, %trigger);
	}

	function GameConnection::onDeath(%client, %obj, %sourceClient, %damageType, %damLoc)
	{
		if(isObject(%obj) && isObject(%obj.holder))
		{
			if(isObject(%obj.holder.client))
				%sourceClient = %obj.holder.client;
			%damageType = $DamageType::ThrowCar;
		}
		Parent::onDeath(%client, %obj, %sourceClient, %damageType, %damLoc);
	}

	function fxDTSBrick::onProjectileHit(%this, %obj, %client)
	{
		if(%obj.getDatablock().noProjectileHit)
			return;

		Parent::onProjectileHit(%this, %obj, %client);
	}
};
activatePackage(PhysicsGunPackage);

function Vehicle::gravHold(%this)
{
	%this.holder = "";
}

function Player::gravHold(%this)
{
	%this.holder = "";
}

function isMountedTo(%a, %b)
{
	if(!isObject(%b))
		return 0;

	%db = %b.getDatablock();
	%count = %db.numMountPoints;
	for(%i = 0; %i < %count; %i++)
	{
		if(%b.getMountedObject(%i) == %a)
			return 1;
	}
	return 0;
}

exec("./Weapon_GravGun.cs");
