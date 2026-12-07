using System;
using System.Runtime.InteropServices;

// Token: 0x020002DE RID: 734
public class MothershipConsumeCompleteCallback : ClientConsumeConsumableCompleteDelegateWrapper
{
	// Token: 0x06004488 RID: 17544 RVA: 0x000746AD File Offset: 0x000728AD
	public MothershipConsumeCompleteCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x06004489 RID: 17545 RVA: 0x000746BC File Offset: 0x000728BC
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<MothershipConsumeConsumableResponse> callbackPair = gchandle.Target as CallbackPair<MothershipConsumeConsumableResponse>;
			if (wasSuccess)
			{
				MothershipConsumeConsumableResponse obj = MothershipConsumeConsumableResponse.FromMothershipResponse(response);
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
