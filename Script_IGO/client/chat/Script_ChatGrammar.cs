$ChatHook[$ChatHook::Num] = "NMH_Grammar";
$ChatHook::Num++;

function NMH_Grammar(%Msg)
{
	%Tokens = "u,r,ne,o,i,pls,im,ima,hes,shes,dont,theyre,playin";
	%Replace = "you,are,any,oh,I,please,I'm,I'm going to,he's,she's,don't,they're,playing";
	%Question = "what,how,why,did,when,where,do,does";
	%Preposition = "so,yeah,ok";
	%WCount = getWordCount(%Msg);
	while(%Tokens !$= "")
	{
		%Tokens = nextToken(%Tokens,"Next",",");
		%Replace = nextToken(%Replace,"New",",");
		for(%i=0;%i < %WCount;%i++)
		{
			%Word = getWord(%Msg,%i);
			if(%Word $= %Next)
			{
				%Msg = setWord(%Msg,%i,%New);
			}
		}
	}
	%Len = strLen(%Msg);
	%First = getSubStr(%Msg,0,1);
	%Msg = strupr(%First) @ getSubStr(%Msg,1,%Len);
	%item[0] = ".";
	%item[1] = "?";
	%item[2] = "!";
	for(%i=0;%i<3;%i++)
	{
		%Punctuation = getSubStr(%Msg,%len-1,1);
		if(%Punctuation $= %item[%i])
		{
			return %Msg;
		}
	}
	while(%Question !$= "")
	{
		%Question = nextToken(%Question,"Next",",");
		%Word = getWord(%Msg,0);
		if(%Word $= %Next)
		{
			%Msg = %Msg@"?";
            %found=1;
			return %Msg;
		}
	}
	if(%WCount > 1) {%Msg = %Msg@".";}
	return %Msg;
}