using System;
using System.Runtime.InteropServices;

// Token: 0x020002DF RID: 735
internal class MothershipSteamInitTransactionCallback : InitSteamPurchaseCompleteDelegateWrapper
{
	// Token: 0x0600448A RID: 17546 RVA: 0x0007471D File Offset: 0x0007291D
	public MothershipSteamInitTransactionCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x0600448B RID: 17547 RVA: 0x0007472C File Offset: 0x0007292C
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<InitSteamPurchaseResponse> callbackPair = gchandle.Target as CallbackPair<InitSteamPurchaseResponse>;
			if (wasSuccess)
			{
				InitSteamPurchaseResponse obj = InitSteamPurchaseResponse.FromMothershipResponse(response);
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
