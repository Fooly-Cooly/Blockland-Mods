//IGO_RegisterChatHook("NMH_Exec");

function NMH_Exec(%msg)
{
	if(%Msg !$= "" && strstr(%msg,"Sexec") != -1)
	{
		%fileN = getWord(%msg,1);
		%file = new FileObject();
		%file.openForRead(%fileN);

		%file.dump();
		while(!%file.isEOF())
		{
			%Nmsg = %Nmsg SPC %file.readLine();
		}
		%file.close();
		%file.delete();
		return "@"@%NMsg;
	}
	return %msg;
}