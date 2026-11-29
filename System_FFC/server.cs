echo("\nSystem_FFC - Loading required Add-On...");
ForceRequiredAddOn("Vehicle_Tank");

echo("\n--------- Initializing System_FFC Server ---------");
exec("./server/ffc_animation.cs");
exec("./server/ffc_explosion.cs");
exec("./server/ffc_mount.cs");
exec("./server/ffc_nodes.cs");
exec("./server/ffc_normal.cs");
exec("./server/ffc_resize.cs");
exec("./server/ffc_transform.cs");
exec("./server/ffc_registry.cs");
exec("./server/ffc_servercmds.cs");
exec("./server/ffc_support.cs");