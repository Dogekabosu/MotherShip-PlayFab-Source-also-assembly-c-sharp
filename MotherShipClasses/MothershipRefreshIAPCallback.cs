using System;
using System.Runtime.InteropServices;

// Token: 0x020002E1 RID: 737
public class MothershipRefreshIAPCallback : MothershipRefreshIAPCompleteDelegateWrapper
{
	// Token: 0x0600448E RID: 17550 RVA: 0x000747FD File Offset: 0x000729FD
	public MothershipRefreshIAPCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x0600448F RID: 17551 RVA: 0x0007480C File Offset: 0x00072A0C
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<MothershipRefreshIAPResponse> callbackPair = gchandle.Target as CallbackPair<MothershipRefreshIAPResponse>;
			if (wasSuccess)
			{
				MothershipRefreshIAPResponse obj = MothershipRefreshIAPResponse.FromMothershipResponse(response);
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
