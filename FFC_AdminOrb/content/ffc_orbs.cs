//-----------------------------------------------------------------------------
// FFC - Admin Orb Datablocks
//-----------------------------------------------------------------------------

datablock ParticleData(FFC_RainbowCameraParticle)
{
	dragCoefficient      = 3.0;
	gravityCoefficient   = 0.0;
	inheritedVelFactor   = 1.0;
	constantAcceleration = 0.0;
	lifetimeMS           = 600;
	lifetimeVarianceMS   = 0;
	textureName          = "base/data/particles/thinRing";
	spinSpeed            = 0.0;
	spinRandomMin        = 0.0;
	spinRandomMax        = 0.0;
	colors[0]            = "1.0 0.0 0.0 0.5";
	colors[1]            = "0.0 1.0 0.0 0.5";
	colors[2]            = "0.0 0.0 1.0 0.5";
	sizes[0]             = 1.50;
	sizes[1]             = 0.75;
	sizes[2]             = 0.25;
	times[0]             = 0.0;
	times[1]             = 0.5;
	times[2]             = 1.0;
	useInvAlpha          = false;
};

datablock ParticleEmitterData(FFC_RainbowCameraEmitter)
{
	ejectionPeriodMS = 6.5;
	periodVarianceMS = 0.0;
	ejectionVelocity = 1.0;
	velocityVariance = 0.6;
	ejectionOffset   = 0.5;
	thetaMin         = 1.5;
	thetaMax         = 90.0;
	phiReferenceVel  = 0.0;
	phiVariance      = 360.0;
	overrideAdvance  = false;
	particles        = "FFC_RainbowCameraParticle";
	useEmitterColors = false;
};

datablock ShapeBaseImageData(FFC_RainbowCameraImage : cameraImage)
{
	stateEmitter[1] = FFC_RainbowCameraEmitter;
	stateEmitter[2] = FFC_RainbowCameraEmitter;
};
