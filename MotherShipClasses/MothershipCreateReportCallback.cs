using System;
using System.Runtime.InteropServices;

// Token: 0x020002E8 RID: 744
public class MothershipCreateReportCallback : CreateReportCompleteDelegateWrapper
{
	// Token: 0x060044A1 RID: 17569 RVA: 0x00074C89 File Offset: 0x00072E89
	public MothershipCreateReportCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x060044A2 RID: 17570 RVA: 0x00074C98 File Offset: 0x00072E98
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<CreateReportResponse> callbackPair = gchandle.Target as CallbackPair<CreateReportResponse>;
			if (wasSuccess)
			{
				CreateReportResponse obj = CreateReportResponse.FromMothershipResponse(response);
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
