using System;
using System.Runtime.InteropServices;

// Token: 0x020002D3 RID: 723
public class MothershipBeginQuestCallback : QuestBeginLoginV2RequestCompleteDelegateWrapper
{
	// Token: 0x0600443F RID: 17471 RVA: 0x0007316F File Offset: 0x0007136F
	public MothershipBeginQuestCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x06004440 RID: 17472 RVA: 0x00073180 File Offset: 0x00071380
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<PlayerQuestBeginLoginV2Response> callbackPair = gchandle.Target as CallbackPair<PlayerQuestBeginLoginV2Response>;
			if (wasSuccess)
			{
				PlayerQuestBeginLoginV2Response obj = PlayerQuestBeginLoginV2Response.FromMothershipResponse(response);
				callbackPair.successCallback(obj);
			}
			else
			{
				callbackPair.errorCallback(error, response.statusCode);
			}
			gchandle.Free();
		}
	}
}
