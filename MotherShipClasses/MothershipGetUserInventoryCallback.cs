using System;
using System.Runtime.InteropServices;

// Token: 0x020002E2 RID: 738
public class MothershipGetUserInventoryCallback : GetUserInventoryCompleteClientDelegateWrapper
{
	// Token: 0x06004490 RID: 17552 RVA: 0x0007486D File Offset: 0x00072A6D
	public MothershipGetUserInventoryCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x06004491 RID: 17553 RVA: 0x0007487C File Offset: 0x00072A7C
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<MothershipGetInventoryResponse> callbackPair = gchandle.Target as CallbackPair<MothershipGetInventoryResponse>;
			if (wasSuccess)
			{
				MothershipGetInventoryResponse obj = MothershipGetInventoryResponse.FromMothershipResponse(response);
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
