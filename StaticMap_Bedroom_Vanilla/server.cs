// ============================================================
// StaticMap_Bedroom_Vanilla - server.cs
// Static Shape Map Datablocks & Standalone Lifecycle Loader
// Original Map by Eric Hartman (Darkstar Interior - Dec 22, 2004)
// Ported to Retail pre-v21 by Fooly Cooly
// Modernized to 3D DTS Static Shape Map by Fooly Cooly
// ============================================================

datablock StaticShapeData(StaticMap_BedroomVanillaData)
{
   shapeFile = "./bedroomVanilla.dts";
};

// ----------------------------------------------------------------------------
// Standalone Fallback & Lifecycle Management
// Allows running directly without System_StaticMaps, or via /loadBedroom
// ----------------------------------------------------------------------------

function spawnBedroomVanilla()
{
   if(isObject(BedroomVanillaStatic) || (isObject(SSM_MapGroup) && isObject(BedroomVanilla)))
      return;

   if(!isObject(MissionGroup))
      return;

   // Backwards-compatibility guard:
   // If a legacy InteriorInstance already loaded the DIF map (e.g. pre-v21 .mis),
   // do not spawn duplicate static geometry.
   for(%i = 0; %i < MissionGroup.getCount(); %i++)
   {
      %obj = MissionGroup.getObject(%i);
      if(%obj.getClassName() $= "InteriorInstance")
         return;
   }

   %room = new StaticShape(BedroomVanillaStatic) {
      position = "84.1401 -113.78 348.812";
      rotation = "0 0 -1 90";
      scale = "1 1 1";
      dataBlock = "StaticMap_BedroomVanillaData";
      canSetIFLs = "0";
   };

   MissionGroup.add(%room);

   // Ensure spawn points on top of the bed exist
   if(!isObject(PlayerDropPoints))
   {
      %dropGroup = new SimGroup(PlayerDropPoints);
      MissionGroup.add(%dropGroup);
   }
   else
   {
      %dropGroup = PlayerDropPoints;
   }

   if(!isObject(BedroomSpawnSphere))
   {
      %spawn = new SpawnSphere(BedroomSpawnSphere) {
         position = "83.3861 -94.3676 287.448";
         rotation = "0 0 1 130.062";
         scale = "0.940827 1.97505 1";
         dataBlock = "SpawnSphereMarker";
         radius = "10";
         sphereWeight = "1";
         indoorWeight = "1";
         outdoorWeight = "1";
      };
      %dropGroup.add(%spawn);
   }
}

function despawnBedroomVanilla()
{
   if(isObject(BedroomVanillaStatic))
      BedroomVanillaStatic.delete();

   if(isObject(BedroomSpawnSphere))
      BedroomSpawnSphere.delete();
}

function serverCmdLoadBedroom(%client)
{
   if(!%client.isAdmin)
      return;

   if(isObject(BedroomVanillaStatic))
      despawnBedroomVanilla();

   spawnBedroomVanilla();
   messageAll('', '\c3%1 \c6spawned the \c3Bedroom Vanilla \c6room model.', %client.getPlayerName());
}

function serverCmdClearBedroom(%client)
{
   if(!%client.isAdmin)
      return;

   if(isObject(BedroomVanillaStatic))
   {
      despawnBedroomVanilla();
      messageAll('', '\c3%1 \c6cleared the \c3Bedroom Vanilla \c6room model.', %client.getPlayerName());
   }
}

package StaticMap_BedroomVanilla_Package
{
   function GameConnection::autoAdminCheck(%this)
   {
      %res = Parent::autoAdminCheck(%this);

      // Only auto-spawn if System_StaticMaps is not actively managing maps
      if(!isFunction("SSM_buildShapeList"))
      {
         spawnBedroomVanilla();
      }

      return %res;
   }

   function GameConnection::spawnPlayer(%this)
   {
      Parent::spawnPlayer(%this);

      if(!isFunction("SSM_buildShapeList") && isObject(BedroomSpawnSphere) && isObject(%this.player))
      {
         if(!%this.hasSpawnedInBedroom)
         {
            %this.hasSpawnedInBedroom = true;
            %this.player.setTransform(BedroomSpawnSphere.position SPC BedroomSpawnSphere.rotation);
         }
      }
   }
};
activatePackage(StaticMap_BedroomVanilla_Package);
