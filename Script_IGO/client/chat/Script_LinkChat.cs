$ChatHook[$ChatHook::Num] = "NMH_LinkChat";
$ChatHook::Num++;

function NMH_LinkChat(%msg)
{
	if(!$Pref::LinkChat) return %msg;
	%token = ":,<,>";
	%msg = strReplace(%msg,"http://","");
	while(%token !$= "")
	{
		%token = nextToken(%token,"next",",");
		%char = strstr(%msg,%next);
		if(%char > -1)
		{
			%rest = getSubStr(%msg,%char,%Len);
			switch$(getSubStr(%msg,%char-1,1))
			{
				case " ":	%msg = getSubStr(%msg,0,%char-1); //possible -2
				default:	%msg = getSubStr(%msg,0,%char);
			}
			break;
		}
	}
	if(%msg !$= "")
	{
		%msg = strReplace(%msg," ","_");
		%msg = "http://"@%msg;
		%msg = %msg SPC %rest;
	}
}