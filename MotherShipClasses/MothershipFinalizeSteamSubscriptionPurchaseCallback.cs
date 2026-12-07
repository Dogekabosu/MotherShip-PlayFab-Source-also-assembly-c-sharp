using System;
using System.Runtime.InteropServices;

// Token: 0x020002DD RID: 733
public class MothershipFinalizeSteamSubscriptionPurchaseCallback : ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper
{
	// Token: 0x06004486 RID: 17542 RVA: 0x0007463D File Offset: 0x0007283D
	public MothershipFinalizeSteamSubscriptionPurchaseCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x06004487 RID: 17543 RVA: 0x0007464C File Offset: 0x0007284C
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<FinalizeSteamSubscriptionPurchaseResponse> callbackPair = gchandle.Target as CallbackPair<FinalizeSteamSubscriptionPurchaseResponse>;
			if (wasSuccess)
			{
				FinalizeSteamSubscriptionPurchaseResponse obj = FinalizeSteamSubscriptionPurchaseResponse.FromMothershipResponse(response);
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
