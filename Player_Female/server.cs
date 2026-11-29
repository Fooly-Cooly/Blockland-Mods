//Node Variables
$FemaleNodes = "bow Lsandal Rsandal earsHuman earsElf HairPart HairUp HairExotic " @
               "LPantsLiner RPantsLiner Leye Reye glasses SkinTorsoNude FaceB FaceA " @
               "TorsoWound skirt Bra shorts Panties SkinTankTop Rshoe Lshoe " @
               "stringTopLiner TankTop shirt pants SkinShirt stringTop ShirtLiner " @
               "SkirtLiner SkinFullNude SkinSkirt SkinLegsNude SkinPants Thong TankTopLiner";

datablock TSShapeConstructor(FemaleAnimations) {

	baseShape  = "./model/Female.dts";
	sequence0  = "./model/female_breath.dsq root";
	sequence1  = "./model/female_run.dsq run";
	sequence2  = "./model/female_walk.dsq walk";
	sequence3  = "./model/female_backrun.dsq back";
	sequence4  = "./model/female_twist.dsq side";
	sequence5  = "./model/female_sleep.dsq crouch";
	sequence6  = "./model/female_root.dsq crouchRun";
	sequence7  = "./model/female_root.dsq crouchBack";
	sequence8  = "./model/female_root.dsq crouchSide";
	sequence9  = "./model/female_look.dsq look";
	sequence10 = "./model/female_lookh.dsq headside";
	sequence11 = "./model/female_root.dsq headup";
	sequence12 = "./model/female_jump.dsq jump";
	sequence13 = "./model/female_standjump.dsq standjump";
	sequence14 = "./model/female_root.dsq fall";
	sequence15 = "./model/female_land.dsq land";
	sequence16 = "./model/female_sword_thrust.dsq armAttack";
	sequence17 = "./model/female_look_spell.dsq armReadyLeft";
	sequence18 = "./model/female_root.dsq armReadyRight";
	sequence19 = "./model/female_root.dsq armReadyBoth";
	sequence20 = "./model/female_sword_charge.dsq spearready";
	sequence21 = "./model/female_sword_big_swing.dsq spearThrow";
	sequence22 = "./model/female_shield.dsq talk";
	sequence23 = "./model/female_death1.dsq death1";
	sequence24 = "./model/female_blink.dsq shiftUp";
	sequence25 = "./model/female_blink.dsq shiftDown";
	sequence26 = "./model/female_blink.dsq shiftAway";
	sequence27 = "./model/female_blink.dsq shiftTo";
	sequence28 = "./model/female_blink.dsq shiftLeft";
	sequence29 = "./model/female_blink.dsq shiftRight";
	sequence30 = "./model/female_blink.dsq rotCW";
	sequence31 = "./model/female_blink.dsq rotCCW";
	sequence32 = "./model/female_blink.dsq undo";
	sequence33 = "./model/female_blink.dsq plant";
	sequence34 = "./model/female_sit.dsq sit";
	sequence35 = "./model/female_sword_thrust.dsq wrench";
	sequence36 = "./model/female_sword_swing.dsq activate";
	sequence37 = "./model/female_sword_swing.dsq activate2";
	sequence38 = "./model/female_root.dsq leftrecoil";

	//Non-Blockland Related
	sequence39 = "./model/female_horseRide.dsq horseRide";
	sequence40 = "./model/female_posture.dsq posture";
	sequence41 = "./model/female_bscale.dsq bscale";
	sequence42 = "./model/female_mage_stance.dsq mage";  
};

datablock AudioProfile(FemalePainSound)
{
	fileName = "./voice/pain50.wav";
	description = AudioClose3d;
	preload = true;
};

datablock AudioProfile(FemaleDeathSound)
{
	fileName = "./voice/death1.wav";
	description = AudioClose3d;
	preload = true;
};

datablock AudioProfile(FemaleFallSound)
{
	fileName = "./voice/fall1.wav";
	description = AudioClose3d;
	preload = true;
};

datablock PlayerData(FemalePlayer : PlayerStandardArmor)
{
	category = "Vehicles";
	shapeFile = "./model/Female.dts";
	//minJetEnergy = 0;
	//jetEnergyDrain = 0;
	//canJet = 0;
	//maxItems   = 10;		//total number of bricks you can carry
	//maxWeapons = 3;		//this will be controlled by mini-game code
	//maxTools = 3;
	//canSetIFLs = 1;
	//scale = "2 2 2";
	//scale = "1.1 1.1 1.1";

	//maxDamage = 15;
	//runforce = 50 * 90;
	//maxForwardSpeed = 4;
	//maxBackwardSpeed = 3;
	//maxSideSpeed = 2;
	//attackpower = 5;
	jumpsound = FemaleFallSound;
	
    //boundingBox		= vectorScale("1.0 0.8 0.4", 4); //"2.5 2.5 2.4";
	boundingBox 		= "0.6 0.6 2.3";
    //crouchBoundingBox	= vectorScale("1.0 0.8 0.4", 4); //"2.5 2.5 2.4";
    //proneBoundingBox	= vectorScale("1.0 0.8 0.4", 4); //"2.5 2.5 2.4";
	
	//maxForwardCrouchSpeed = 2;
	//maxBackwardCrouchSpeed = 1;
	//maxSideCrouchSpeed = 1;

	//mass = 50;
	//mass = 90;

	//jumpForce = 4 * 90; //8.3 * 90;
    //jumpDelay = 0.2;

	//minImpactSpeed = 160;
	//speedDamageScale = 4.8;
    
	PainSound	= FemalePainSound;
	DeathSound	= FemaleDeathSound;

	//BrickDestroyMaxVolume = 150;
	//BrickMaxJumpHeight = 0;
	uiName = "Female Player";
	rideable = true;
	canRide = true;
	//BrickKillRadius = 2;
	//skinColor = "0.55 0.7 0.55 1";
	//FollowAnim = "ArmReadyBoth";
	renderFirstPerson = 1;
	renderWhenDestroyed = 1;
	
	//boxHeadBackPercentage = 0;
	//boxHeadFrontPercentage = 1;
	//boxHeadLeftPercentage = 0;
	//boxHeadPercentage = 0.85;
	//boxHeadRightPercentage = 1;
	//boxTorsoPercentage = 0.55;
	//boxNormalHeadPercentage = 0.83;
	//boxNormalTorsoPercentage = 0.49;
	
	//jumpForce = 747;
	
	maxFreelookAngle = 3.57;
	maxLookAngle = 1.57;
	minLookAngle = -1.57;
	maxSideSpeed = 6;
	
	numMountPoints = 0;
};

function FemalePlayer::onNewDataBlock(%this, %obj)
{
	%obj.setScale("1.1 1.1 1.1");
	%obj.canSetIFLs = 1;
	%this.hideAllNodes(%obj);
	%obj.unHideNode("earsHuman");
	%obj.unHideNode("HairExotic");
	%obj.unHideNode("Leye");
	%obj.unHideNode("Reye");
	%obj.unHideNode("FaceA");
	%obj.setActionThread("bscale", 1, 0);
	%obj.setActionThread("posture", 1, 0);
	%obj.setIFLFrame("lip", 5);
	%obj.setIFLFrame("skin", 2);
	%obj.setIFLFrame("eye", 1);

	%randomIFLs = "Shirt1 Shirt2 Shirt3 ShirtLiner Pants1 Pants2 PantsLiner";
	%count = getWordCount(%randomIFLs);
	for(%i = 0; %i < %count; %i++)
		%obj.setIFLFrame(getWord(%randomIFLs, %i), getRandom(0, 52));

	%this.setBottom(%obj, "pants");
	%this.setTop(%obj, "shirt");
}

function FemalePlayer::setBottom(%this, %obj, %type)
{
	if(%type $= "")
		return error("Bottom type not entered.");
	%obj.bottomNude = 0;
	//Nude
	%obj.hideNode(SkinLegsNude);
	%obj.hideNode(SkinTorsoNude);
	%obj.hideNode(SkinFullNude);
	//pants
	%obj.hideNode(pants);
	%obj.hideNode(SkinPants);
	%obj.hideNode(LPantsLiner);
	%obj.hideNode(RPantsLiner);
	//skirt
	%obj.hideNode(skirt);
	%obj.hideNode(SkirtLiner);
	%obj.hideNode(SkinSkirt);
	//shorts
	%obj.hideNode(shorts);
	//thong
	%obj.hideNode(thong);
	//panties
	%obj.hideNode(panties);
	switch$(%type)
	{
		case "pants":
			%obj.unHideNode(SkinPants);
			%obj.unHideNode(pants);
			%obj.unHideNode(LPantsLiner);
			%obj.unHideNode(RPantsLiner);
			if(%obj.topNude == 1)
				%obj.unHideNode(SkinTorsoNude);
				
		case "skirt":
			%obj.unHideNode(SkinSkirt);
			%obj.unHideNode(skirt);
			%obj.unHideNode(SkirtLiner);
			if(%obj.topNude == 1)
				%obj.unHideNode(SkinTorsoNude);
				
		case "shorts":
			%obj.unHideNode(shorts);
			if(%obj.topNude != 1)
				%obj.unHideNode(SkinLegsNude);
			else if(%obj.topNude == 1)
				%obj.unHideNode(SkinFullNude);
				
		case "thong":
			%obj.unHideNode(Thong);
			if(%obj.topNude != 1)
				%obj.unHideNode(SkinLegsNude);
			else if(%obj.topNude == 1)
				%obj.unHideNode(SkinFullNude);
				
		case "panties":
			%obj.unHideNode(panties);
			if(%obj.topNude != 1)
				%obj.unHideNode(SkinLegsNude);
			else if(%obj.topNude == 1)
				%obj.unHideNode(SkinFullNude);
				
		default:
			if(%obj.topNude != 1)
				%obj.unHideNode(SkinLegsNude);
			else if(%obj.topNude == 1)
				%obj.unHideNode(SkinFullNude);
			%obj.bottomNude = 1;
	}
}

function FemalePlayer::setTop(%this, %obj, %type)
{
	if(%type $= "")
		return error("Top type not entered.");
	%obj.topNude = 0;
	//Nude
	%obj.hideNode(SkinLegsNude);
	%obj.hideNode(SkinTorsoNude);
	%obj.hideNode(SkinFullNude);
	//Tank Top
	%obj.hideNode(SkinTankTop);
	%obj.hideNode(TankTop);
	%obj.hideNode(TankTopLiner);
	//shirt
	%obj.hideNode(shirt);
	%obj.hideNode(ShirtLiner);
	%obj.hideNode(SkinShirt);
	//string Top
	%obj.hideNode(stringTop);
	%obj.hideNode(stringTopLiner);
	//Bra
	%obj.hideNode(Bra);
	switch$(%type)
	{
		case "tanktop":
			%obj.unHideNode(SkinTankTop);
			%obj.unHideNode(TankTop);
			%obj.unHideNode(TankTopLiner);
			if(%obj.bottomNude == 1)
				%obj.unHideNode(SkinLegsNude);

		case "shirt":
			%obj.unHideNode(SkinShirt);
			%obj.unHideNode(shirt);
			%obj.unHideNode(ShirtLiner);
			if(%obj.bottomNude == 1)
				%obj.unHideNode(SkinLegsNude);

		case "stringtop":
			%obj.unHideNode(stringTop);
			%obj.unHideNode(stringTopLiner);
			if(%obj.bottomNude != 1)
				%obj.unHideNode(SkinTorsoNude);
			else
				%obj.unHideNode(SkinFullNude);

		case "bra":
			%obj.unHideNode(Bra);
			if(%obj.bottomNude != 1)
				%obj.unHideNode(SkinTorsoNude);
			else
				%obj.unHideNode(SkinFullNude);

		default:
			if(%obj.bottomNude != 1)
				%obj.unHideNode(SkinTorsoNude);
			else
				%obj.unHideNode(SkinFullNude);
			%obj.topNude = 1;
	}
}

function FemalePlayer::hideAllNodes(%this, %obj)
{
	%count = getWordCount($FemaleNodes);
	for(%i = 0; %i < %count; %i++)
		%obj.hideNode(getWord($FemaleNodes, %i));
}

function serverCmdsetBottom(%client, %type)
{
	if(!isObject(%player = %client.player) || %player.getDataBlock().getName() !$= "FemalePlayer")
		return;
	%type = strLwr(%type);
	%player.getDataBlock().setBottom(%player, %type);
}

function serverCmdsetTop(%client, %type)
{
	if(!isObject(%player = %client.player) || %player.getDataBlock().getName() !$= "FemalePlayer")
		return;
	%type = strLwr(%type);
	%player.getDataBlock().setTop(%player, %type);
}

function serverCmdsetIFLFrame(%client, %IFL, %frame)
{
	if(!isObject(%player = %client.player) || !%player.canSetIFLs)
		return;
	%player.setIFLFrame(%IFL, %frame);
}

function serverCmdnode(%client, %node, %bool)
{
	if(!isObject(%player = %client.player) || %player.getDataBlock().getName() !$= "FemalePlayer")
		return;
	if(%bool) %player.unHideNode(%node);
	else %player.hideNode(%node);
}

function FemalePlayer::onMount(%this, %player, %vehicle, %d, %e, %f)
{
	if(%vehicle.dataBlock $= "HorseArmor")
		%player.schedule(33, setActionThread, horseRide, 1, 0);
	Parent::onMount(%this, %player, %vehicle, %d, %e, %f);
}

function FemalePlayer::onCollision(%this, %obj, %col, %fade, %pos, %norm)
{
	Parent::onCollision(%this, %obj, %col, %fade, %pos, %norm);

	// Only bump if colliding with an active, living player
	if(!isObject(%col) || !(%col.getType() & $TypeMasks::PlayerObjectType))
		return;

	if(%obj.getState() $= "Dead" || %col.getState() $= "Dead")
		return;

	// Cooldown debounce to prevent multi-tick physics spam
	%currTime = getSimTime();
	if(%currTime - %obj.lastBumpTime < 300)
		return;

	%obj.lastBumpTime = %currTime;
	%col.lastBumpTime = %currTime;

	// Calculate horizontal bump direction from colliding player toward the other
	%vec = vectorSub(%col.getPosition(), %obj.getPosition());
	%vec = getWord(%vec, 0) SPC getWord(%vec, 1) SPC 0;
	if(vectorLen(%vec) < 0.01)
		%dir = %obj.getForwardVector();
	else
		%dir = vectorNormalize(%vec);

	// Bump the other player back slightly, with small recoil for the colliding player
	%pushForce = 400;
	%recoilForce = 200;
	%col.applyImpulse(%col.getPosition(), vectorAdd(vectorScale(%dir, %pushForce), "0 0 150"));
	%obj.applyImpulse(%obj.getPosition(), vectorAdd(vectorScale(%dir, -%recoilForce), "0 0 100"));
}