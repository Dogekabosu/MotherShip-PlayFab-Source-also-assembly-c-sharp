using System;
using System.Runtime.InteropServices;

// Token: 0x020002E0 RID: 736
internal class MothershipSteamFinalizeTransactionCallback : FinalizeSteamPurchaseCompleteDelegateWrapper
{
	// Token: 0x0600448C RID: 17548 RVA: 0x0007478D File Offset: 0x0007298D
	public MothershipSteamFinalizeTransactionCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x0600448D RID: 17549 RVA: 0x0007479C File Offset: 0x0007299C
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<FinalizeSteamPurchaseResponse> callbackPair = gchandle.Target as CallbackPair<FinalizeSteamPurchaseResponse>;
			if (wasSuccess)
			{
				FinalizeSteamPurchaseResponse obj = FinalizeSteamPurchaseResponse.FromMothershipResponse(response);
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
