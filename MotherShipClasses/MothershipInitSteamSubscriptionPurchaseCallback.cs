using System;
using System.Runtime.InteropServices;

// Token: 0x020002DC RID: 732
public class MothershipInitSteamSubscriptionPurchaseCallback : ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper
{
	// Token: 0x06004484 RID: 17540 RVA: 0x000745CD File Offset: 0x000727CD
	public MothershipInitSteamSubscriptionPurchaseCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x06004485 RID: 17541 RVA: 0x000745DC File Offset: 0x000727DC
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<InitSteamSubscriptionPurchaseResponse> callbackPair = gchandle.Target as CallbackPair<InitSteamSubscriptionPurchaseResponse>;
			if (wasSuccess)
			{
				InitSteamSubscriptionPurchaseResponse obj = InitSteamSubscriptionPurchaseResponse.FromMothershipResponse(response);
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
