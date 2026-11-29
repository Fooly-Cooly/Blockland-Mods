exec("./content/slice.cs");
exec("./content/windscar.cs");
exec("./content/adamantBarrage.cs");

datablock ItemData(TetsaigaItem)
{
	category	= "Weapon"; // Mission editor category
	className	= "Weapon"; // For inventory system

	shapeFile	= "./content/tetsaiga.dts";
	mass		= 1;
	density		= 0.2;
	elasticity	= 0.2;
	friction	= 0.6;
	emap		= true;

	uiName			= "Tetsaiga";
	//iconName		= "./content/tetsaiga";
	doColorShift	= true;
	colorShiftColor	= "0.800 0.800 0.800 1.000";

	image	= TetsaigaImage;
	canDrop = true;
};

datablock ShapeBaseImageData(TetsaigaImage)
{
	shapeFile			= "./content/tetsaiga.dts";
	emap				= true;
	mountPoint			= 0;
	offset				= "0 0 0";
	correctMuzzleVector = false;
	eyeOffset			= "0.7 1.2 -0.25";
	className			= "WeaponImage";
	item				= TetsaigaItem;
	ammo				= "";
	projectile			= TetsaigaProjectile;
	SecondProjectile	= gunProjectile;
	projectileType		= Projectile;
	melee				= true;
	doRetraction		= false;
	armReady			= true;
	doColorShift		= true;
	colorShiftColor		= TetsaigaItem.colorShiftColor;

	// Initial start up state
	stateName[0]					= "Activate";
	stateTimeoutValue[0]			= 0.5;
	stateTransitionOnTimeout[0]		= "Ready";
	stateSound[0]					= swordDrawSound;

	stateName[1]					= "Ready";
	stateScript[1]                  = "onUse";
	stateTransitionOnTriggerDown[1]	= "PreFire";
	stateAllowImageChange[1]		= true;

	stateName[2]					= "PreFire";
	stateScript[2]                  = "onPreFire";
	stateAllowImageChange[2]        = true;
	stateTimeoutValue[2]            = 0.1;
	stateTransitionOnTimeout[2]     = "Fire";

	stateName[3]                    = "Fire";
	stateTransitionOnTimeout[3]     = "CheckFire";
	stateTimeoutValue[3]            = 0.2;
	stateFire[3]                    = true;
	stateAllowImageChange[3]        = true;
	stateSequence[3]                = "Fire";
	stateScript[3]                  = "onFire";
	stateWaitForTimeout[3]			= true;

	stateName[4]					= "CheckFire";
	stateTransitionOnTriggerUp[4]	= "StopFire";
	stateTransitionOnTriggerDown[4]	= "Fire";

	
	stateName[5]                    = "StopFire";
	stateTransitionOnTimeout[5]     = "Ready";
	stateTimeoutValue[5]            = 0.2;
	stateAllowImageChange[5]        = true;
	stateWaitForTimeout[5]			= true;
	stateSequence[5]                = "StopFire";
	stateScript[5]                  = "onStopFire";
};

datablock ShapeBaseImageData(RedTetsaigaImage : TetsaigaImage)
{
	SecondProjectile	= WindScarProjectile;
	colorShiftColor		= "0.7 0 0 1";
};

datablock ShapeBaseImageData(DiamondTetsaigaImage : TetsaigaImage)
{
	SecondProjectile	= AdamantProjectile;
	colorShiftColor		= "0.5 0.7 1 1";
};

package Tetsaiga
{
	function TetsaigaImage::onUse(%this,%obj,%slot){%obj.TetsaigaForm = 1;}
	function TetsaigaImage::onPreFire(%this,%obj,%slot){%obj.playthread(2,armattack);}
	function RedTetsaigaImage::onPreFire(%this,%obj,%slot){%obj.playthread(2,armattack);}
	function DiamondTetsaigaImage::onPreFire(%this,%obj,%slot){%obj.playthread(2,armattack);}
	function TetsaigaImage::onFire(%this,%obj,%slot){parent::onFire(%this,%obj,%slot);%obj.TetsaigaSwingCnt++;}
	function RedTetsaigaImage::onFire(%this,%obj,%slot){parent::onFire(%this,%obj,%slot);%obj.TetsaigaSwingCnt++;}
	function DiamondTetsaigaImage::onFire(%this,%obj,%slot){parent::onFire(%this,%obj,%slot);%obj.TetsaigaSwingCnt++;}

	function TetsaigaImage::onStopFire(%this,%obj,%slot)
	{
		%obj.playthread(2,root);
		switch(%obj.TetsaigaSwingCnt)
		{
			case 1:	if(%obj.TetsaigaForm != 1){TetsaigaAttack(%this,%obj,%slot);}
			case 2:	if(%obj.TetsaigaForm == 3){%obj.TetsaigaForm = 1;}else{%obj.TetsaigaForm++;}
				switch(%obj.TetsaigaForm)
				{
					case 1:	%obj.unMountImage(0);%obj.mountimage(TetsaigaImage,0);
					case 2:	%obj.unMountImage(0);%obj.mountimage(RedTetsaigaImage,0);
					case 3:	%obj.unMountImage(0);%obj.mountimage(DiamondTetsaigaImage,0);
				}
		}
		%obj.TetsaigaSwingCnt=0;
	}
	function RedTetsaigaImage::onStopFire(%this, %obj, %slot)
	{
		TetsaigaImage::onStopFire(%this, %obj, %slot);
	}

	function DiamondTetsaigaImage::onStopFire(%this, %obj, %slot)
	{
		TetsaigaImage::onStopFire(%this, %obj, %slot);
	}
};
activatePackage(Tetsaiga);

function TetsaigaAttack(%this, %obj, %slot)
{
	if((%obj.lastTetsaigaAttack + 1000) > getSimTime())
		return;
	%obj.lastTetsaigaAttack = getSimTime();

	%Projectile = %this.SecondProjectile;
	if(isObject(%Projectile))
	{
		%Client = %obj.client;
		%obj.playThread(2, shiftAway);
		%vector = %obj.getEyeVector();
		%initialPos = %obj.getEyePoint();
		%objectVelocity = %obj.getVelocity();
		%vector1 = VectorScale(%vector, %Projectile.muzzleVelocity);
		%vector2 = VectorScale(%objectVelocity, %Projectile.velInheritFactor);
		%velocity = VectorAdd(%vector1, %vector2);
		for(%i = 0; %i < 10; %i++)
		{
			switch(%obj.TetsaigaForm)
			{
				case 2: %XYZ = "0 0" SPC ((%i - 4.5) * 31.415926 * 0.003);
				case 3: %X = (getRandom() - 0.5) * 31.415926 * 0.005;
					%Y = (getRandom() - 0.5) * 31.415926 * 0.005;
					%Z = (getRandom() - 0.5) * 31.415926 * 0.005;
					%XYZ = %X SPC %Y SPC %Z;
			}
			%Matrix = MatrixCreateFromEuler(%XYZ);
			%InitVelocity = MatrixMulVector(%Matrix, %velocity);
			%p = new (%this.projectileType)()
			{
				dataBlock = %Projectile;
				initialVelocity = %InitVelocity;
				initialPosition = %initialPos;
				sourceObject = %obj;
				sourceSlot = %slot;
				client = %Client;
			};
			MissionCleanup.add(%p);
		}	
	}
}