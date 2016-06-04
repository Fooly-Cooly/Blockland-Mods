$ChatHook::Num = 0;
$ChatHook[$ChatHook::Num] = "";

function IGO_AdminChat(%val)
{
	if(!%val) return;
	newMessageHud.channel = "Admin";
	NMH_Channel.setValue("\c2Admin:");
	canvas.pushdialog("newMessageHud");
}

package IGO_ChatHook
{
	function newMessageHud::onWake(%this)
	{
		%this.updatePosition();
		%this.updateTypePosition();
	}

	function NMH_Type::send(%this)
	{
		%msg = %this.getValue();
		if(%msg $= "") return;
		if(newMessageHud.channel $= "Admin")
		{
			commandToServer('AdminMessageSent',%this.getValue());
			commandToServer('stopTalking');
		}
		else
		{
			%first = getSubStr(%msg,0,1);
			if(%first $= "!")
			{
				%arg = strReplace(restWords(%msg)," ",","); 
				%cmd = getSubStr(%msg,1,strlen(getWord(%msg,0)));
				eval(%cmd@"("@%arg@");");
			}
			else if(%first !$= "/")
			{
				for(%i=0;%i<$ChatHook::Num;%i++)
				{
					%msg = eval($ChatHook[%i]@"(\""@%msg@"\");");
				}
			}
			%this.setValue(%msg);
			Parent::Send(%this);
			NMH_Type.setValue("");
		}
		canvas.popdialog(newMessageHud);
	}
};
ActivatePackage(IGO_ChatHook);

exec("./chat/Script_ChatGrammar.cs");
exec("./chat/Script_LinkChat.cs");