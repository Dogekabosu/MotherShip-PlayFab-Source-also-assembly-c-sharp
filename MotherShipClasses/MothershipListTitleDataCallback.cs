using System;
using System.Runtime.InteropServices;

// Token: 0x020002ED RID: 749
public class MothershipListTitleDataCallback : ListMothershipTitleDataCompleteDelegateWrapper
{
	// Token: 0x060044AE RID: 17582 RVA: 0x00074EAF File Offset: 0x000730AF
	public MothershipListTitleDataCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x060044AF RID: 17583 RVA: 0x00074EC0 File Offset: 0x000730C0
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData == IntPtr.Zero)
		{
			return;
		}
		GCHandle gchandle = (GCHandle)userData;
		try
		{
			CallbackPair<ListClientMothershipTitleDataResponse> callbackPair = gchandle.Target as CallbackPair<ListClientMothershipTitleDataResponse>;
			if (wasSuccess)
			{
				ListClientMothershipTitleDataResponse obj = ListClientMothershipTitleDataResponse.FromMothershipResponse(response);
				Action<ListClientMothershipTitleDataResponse> successCallback = callbackPair.successCallback;
				if (successCallback != null)
				{
					successCallback(obj);
				}
			}
			else
			{
				Action<MothershipError, int> errorCallback = callbackPair.errorCallback;
				if (errorCallback != null)
				{
					errorCallback(error, response.statusCode);
				}
			}
		}
		finally
		{
			gchandle.Free();
		}
	}
}
