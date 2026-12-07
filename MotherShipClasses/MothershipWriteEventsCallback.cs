using System;
using System.Runtime.InteropServices;

// Token: 0x020002F4 RID: 756
public class MothershipWriteEventsCallback : WriteEventsCompleteClientDelegateWrapper
{
	// Token: 0x060044CB RID: 17611 RVA: 0x00075561 File Offset: 0x00073761
	public MothershipWriteEventsCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x060044CC RID: 17612 RVA: 0x00075570 File Offset: 0x00073770
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<MothershipWriteEventsResponse> callbackPair = gchandle.Target as CallbackPair<MothershipWriteEventsResponse>;
			if (wasSuccess)
			{
				MothershipWriteEventsResponse obj = MothershipWriteEventsResponse.FromMothershipResponse(response);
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
