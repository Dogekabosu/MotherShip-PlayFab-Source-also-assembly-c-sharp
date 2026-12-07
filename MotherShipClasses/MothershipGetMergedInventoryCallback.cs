using System;
using System.Runtime.InteropServices;

// Token: 0x020002E3 RID: 739
public class MothershipGetMergedInventoryCallback : GetMergedInventoryCompleteClientDelegateWrapper
{
	// Token: 0x06004492 RID: 17554 RVA: 0x000748DD File Offset: 0x00072ADD
	public MothershipGetMergedInventoryCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x06004493 RID: 17555 RVA: 0x000748EC File Offset: 0x00072AEC
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<MothershipGetMergedInventoryResponse> callbackPair = gchandle.Target as CallbackPair<MothershipGetMergedInventoryResponse>;
			if (wasSuccess)
			{
				MothershipGetMergedInventoryResponse obj = MothershipGetMergedInventoryResponse.FromMothershipResponse(response);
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
