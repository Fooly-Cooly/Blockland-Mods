datablock AudioProfile(WindBlastExplosionSound)
{
   filename    = "base/data/sound/explode1.wav";
   description = AudioClose3d;
   preload = false;
};

datablock AudioProfile(WindBlastFireSound)
{
   filename    = "base/data/sound/bowShoot.wav";
   description = AudioClose3d;
   preload = true;
};

datablock ParticleData(WindScarTrailParticle)
{
	dragCoefficient		= 3.0;
	windCoefficient		= 0.0;
	gravityCoefficient	= 0.0;
	inheritedVelFactor	= 0.0;
	constantAcceleration	= 0.0;
	lifetimeMS		= 600;
	lifetimeVarianceMS	= 0;
	spinSpeed		= 10.0;
	spinRandomMin		= -50.0;
	spinRandomMax		= 50.0;
	useInvAlpha		= false;
	animateTexture		= false;
	textureName		= "base/data/particles/cloud";
	colors[0]		= "1 1 0.3 1";
	colors[1]		= "1 1 0.3 1";
	sizes[0]		= 1.2;
	sizes[1]		= 3.3;
	times[0]		= 0.0;
	times[1]		= 1.0;
};

datablock ParticleEmitterData(WindScarTrailEmitter)
{
	ejectionPeriodMS	= 5;
	periodVarianceMS	= 0;
	ejectionVelocity	= 25;
	velocityVariance	= 15;
	ejectionOffset		= 0;
	thetaMin		= 0.0;
	thetaMax		= 0.0;
	particles		= WindScarTrailParticle;
};

datablock ParticleData(WindScarExplosionParticle)
{
	dragCoefficient		= 3.0;
	windCoefficient		= 0.0;
	gravityCoefficient	= 0.5;
	inheritedVelFactor	= 0.0;
	constantAcceleration	= 0.0;
	lifetimeMS		= 900;
	lifetimeVarianceMS	= 300;
	spinSpeed		= 10.0;
	spinRandomMin		= -50.0;
	spinRandomMax		= 50.0;
	useInvAlpha		= true;
	animateTexture		= false;
	textureName		= "base/data/particles/cloud";
	colors[0]		= "1.0 1.0 1.0 0.9";
	colors[1]		= "1.0 1.0 1.0 0.5";
	sizes[0]		= 4.0;
	sizes[1]		= 7.0;
	times[0]		= 0.0;
	times[1]		= 1.0;
};

datablock ParticleEmitterData(WindScarExplosionEmitter)
{
	ejectionPeriodMS	= 7;
	periodVarianceMS	= 0;
	lifeTimeMS		= 21;
	ejectionVelocity	= 8;
	velocityVariance	= 1.0;
	ejectionOffset		= 0.0;
	thetaMin		= 0;
	thetaMax		= 90;
	phiReferenceVel		= 0;
	phiVariance		= 360;
	overrideAdvance		= false;
	particles		= "WindScarExplosionParticle";
};

datablock ParticleData(WindScarExplosionParticle2)
{
	dragCoefficient		= 0.1;
	windCoefficient		= 0.0;
	gravityCoefficient	= 2.0;
	inheritedVelFactor	= 0.0;
	constantAcceleration	= 0.0;
	lifetimeMS		= 1000;
	lifetimeVarianceMS	= 500;
	spinSpeed		= 10.0;
	spinRandomMin		= -50.0;
	spinRandomMax		= 50.0;
	useInvAlpha		= true;
	animateTexture		= false;
	textureName		= "base/data/particles/cloud";
	colors[0]		= "1.0 1.0 1.0 1.0";
	colors[1]		= "1.0 1.0 1.0 0.5";
	sizes[0]		= 0.5;
	sizes[1]		= 0.5;
	times[0]		= 0.0;
	times[1]		= 1.0;
};

datablock ParticleEmitterData(WindScarExplosionEmitter2)
{
	ejectionPeriodMS	= 1;
	periodVarianceMS	= 0;
	lifetimeMS		= 7;
	ejectionVelocity	= 15;
	velocityVariance	= 5.0;
	ejectionOffset		= 0.0;
	thetaMin		= 0;
	thetaMax		= 90;
	phiReferenceVel		= 0;
	phiVariance		= 360;
	overrideAdvance		= false;
	particles		= "WindScarExplosionParticle2";
};

datablock ExplosionData(WindScarExplosion)
{
   lifeTimeMS = 150;
   soundProfile = WindBlastExplosionSound;
   emitter[0] = WindScarExplosionEmitter;
   emitter[1] = WindScarExplosionEmitter2;
   //particleDensity = 30;
   //particleRadius = 1.0;
   faceViewer     = true;
   explosionScale = "1 1 1";
   shakeCamera = true;
   camShakeFreq = "7.0 8.0 7.0";
   camShakeAmp = "10.0 1.0 1.0";
   camShakeDuration = 10.0;
   camShakeRadius = 5.0;
   // Dynamic light
   lightStartRadius = 4;
   lightEndRadius = 3;
   lightStartColor = "0.45 0.3 0.1";
   lightEndColor = "0 0 0";
   //impulse
   impulseRadius = 3.5;
   impulseForce = 3500;
   //radius damage
   radiusDamage        = 40;
   damageRadius        = 3.5;
};

//projectile
AddDamageType("TetsaigaDirect",   '<bitmap:add-ons/Weapon_Sword/CI_sword> %1',       '%2 <bitmap:add-ons/Weapon_Sword/CI_sword> %1',1,1);
AddDamageType("TetsaigaRadius",   '<bitmap:add-ons/Weapon_Sword/CI_sword> %1', '%2 <bitmap:add-ons/Weapon_Sword/CI_sword> %1',1,0);
datablock ProjectileData(WindScarProjectile)
{
   projectileShapeName = "";
   directDamage        = 75;
   directDamageType  = $DamageType::TetsaigaDirect;
   radiusDamageType  = $DamageType::TetsaigaRadius;
   impactImpulse	   = 3000;
   verticalImpulse	   = 1500;
   explosion           = WindScarExplosion;
   particleEmitter     = WindScarTrailEmitter;

   brickExplosionRadius = 0;
   brickExplosionImpact = true; //destroy a brick if we hit it directly?
   brickExplosionForce  = 20;
   brickExplosionMaxVolume = 200;
   brickExplosionMaxVolumeFloating = 200;

   muzzleVelocity      = 50;
   velInheritFactor    = 1;

   armingDelay         = 0;
   lifetime            = 5000;
   fadeDelay           = 19500;
   bounceElasticity    = 0;
   bounceFriction      = 0;
   isBallistic         = true;
   gravityMod = 0.9;

   hasLight    = false;
   lightRadius = 3.0;
   lightColor  = "0 0 0.5";

   uiName = "Wind Scar";
};