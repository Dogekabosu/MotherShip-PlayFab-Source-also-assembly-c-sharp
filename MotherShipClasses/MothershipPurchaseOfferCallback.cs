using System;
using System.Runtime.InteropServices;

// Token: 0x020002D9 RID: 729
public class MothershipPurchaseOfferCallback : PurchaseOfferRequestCompleteDelegateWrapper
{
	// Token: 0x0600447E RID: 17534 RVA: 0x0007447D File Offset: 0x0007267D
	public MothershipPurchaseOfferCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x0600447F RID: 17535 RVA: 0x0007448C File Offset: 0x0007268C
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<MothershipPurchaseOfferResponse> callbackPair = gchandle.Target as CallbackPair<MothershipPurchaseOfferResponse>;
			if (wasSuccess)
			{
				MothershipPurchaseOfferResponse obj = MothershipPurchaseOfferResponse.FromMothershipResponse(response);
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
