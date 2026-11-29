//---Tetsaiga Normal Hit
datablock ParticleData(tetsaigaExplosionParticle)
{
   dragCoefficient	= 2;
   gravityCoefficient	= 1.0;
   inheritedVelFactor	= 0.2;
   constantAcceleration	= 0.0;
   spinRandomMin	= -90;
   spinRandomMax	= 90;
   lifetimeMS		= 500;
   lifetimeVarianceMS	= 300;
   textureName		= "base/data/particles/chunk";
   colors[0]		= "0.7 0.7 0.9 0.9";
   colors[1]		= "0.9 0.9 0.9 0.0";
   sizes[0]		= 0.5;
   sizes[1]		= 0.25;
};

datablock ParticleEmitterData(tetsaigaExplosionEmitter)
{
   ejectionPeriodMS	= 7;
   periodVarianceMS	= 0;
   ejectionVelocity	= 8;
   velocityVariance	= 1.0;
   ejectionOffset	= 0.0;
   thetaMin		= 0;
   thetaMax		= 60;
   phiReferenceVel	= 0;
   phiVariance		= 360;
   overrideAdvance	= false;
   particles		= "tetsaigaExplosionParticle";
   uiName		= "Tetsaiga Hit";
};

datablock ExplosionData(tetsaigaExplosion)
{
   lifeTimeMS		= 500;
   soundProfile		= swordHitSound;
   particleEmitter	= tetsaigaExplosionEmitter;
   particleDensity	= 10;
   particleRadius	= 0.2;
   faceViewer		= true;
   explosionScale	= "1 1 1";
   shakeCamera		= true;
   camShakeFreq		= "20.0 22.0 20.0";
   camShakeAmp		= "1.0 1.0 1.0";
   camShakeDuration	= 0.5;
   camShakeRadius	= 10.0;
   lightStartRadius	= 3;
   lightEndRadius	= 0;
   lightStartColor	= "00.0 0.2 0.6";
   lightEndColor	= "0 0 0";
};

AddDamageType("tetsaiga", '<bitmap:add-ons/Weapon_Sword/CI_sword> %1', '%2 <bitmap:add-ons/Weapon_Sword/CI_sword> %1', 0.75, 1);

datablock ProjectileData(TetsaigaProjectile)
{
   directDamage		= 35;
   directDamageType	= $DamageType::Sword;
   radiusDamageType	= $DamageType::Sword;
   explosion		= tetsaigaExplosion;
   muzzleVelocity	= 50;
   velInheritFactor	= 1;
   armingDelay		= 0;
   lifetime		= 100;
   fadeDelay		= 70;
   bounceElasticity	= 0;
   bounceFriction	= 0;
   isBallistic		= false;
   gravityMod		= 0.0;
   hasLight		= false;
   lightRadius		= 3.0;
   lightColor		= "0 0 0.5";
   uiName		= "Tetsaiga Slice";
};