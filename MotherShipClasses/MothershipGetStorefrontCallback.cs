using System;
using System.Runtime.InteropServices;

// Token: 0x020002D8 RID: 728
public class MothershipGetStorefrontCallback : GetStorefrontRequestCompleteDelegateWrapper
{
	// Token: 0x0600447C RID: 17532 RVA: 0x0007440A File Offset: 0x0007260A
	public MothershipGetStorefrontCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x0600447D RID: 17533 RVA: 0x0007441C File Offset: 0x0007261C
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<MothershipGetStorefrontResponse> callbackPair = gchandle.Target as CallbackPair<MothershipGetStorefrontResponse>;
			if (wasSuccess)
			{
				MothershipGetStorefrontResponse obj = MothershipGetStorefrontResponse.FromMothershipResponse(response);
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
