using System;
using System.Runtime.InteropServices;

// Token: 0x020002DA RID: 730
public class MothershipGetMySubscriptionCallback : ClientGetMySubscriptionCompleteDelegateWrapper
{
	// Token: 0x06004480 RID: 17536 RVA: 0x000744ED File Offset: 0x000726ED
	public MothershipGetMySubscriptionCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x06004481 RID: 17537 RVA: 0x000744FC File Offset: 0x000726FC
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<GetMySubscriptionsResponse> callbackPair = gchandle.Target as CallbackPair<GetMySubscriptionsResponse>;
			if (wasSuccess)
			{
				GetMySubscriptionsResponse obj = GetMySubscriptionsResponse.FromMothershipResponse(response);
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
