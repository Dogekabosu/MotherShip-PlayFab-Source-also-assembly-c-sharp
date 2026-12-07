using System;
using System.Runtime.InteropServices;

// Token: 0x020002EB RID: 747
public class MothershipGetPlayerProgressionTressCallback : GetProgressionTreesForPlayerCompleteClientDelegateWrapper
{
	// Token: 0x060044AB RID: 17579 RVA: 0x00074E21 File Offset: 0x00073021
	public MothershipGetPlayerProgressionTressCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x060044AC RID: 17580 RVA: 0x00074E30 File Offset: 0x00073030
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<GetProgressionTreesForPlayerResponse> callbackPair = gchandle.Target as CallbackPair<GetProgressionTreesForPlayerResponse>;
			if (wasSuccess)
			{
				GetProgressionTreesForPlayerResponse obj = GetProgressionTreesForPlayerResponse.FromMothershipResponse(response);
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
