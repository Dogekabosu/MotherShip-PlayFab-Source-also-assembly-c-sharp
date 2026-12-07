using System;
using System.Runtime.InteropServices;

// Token: 0x020002EA RID: 746
public class MothershipGetPlayerProgressionCallback : GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper
{
	// Token: 0x060044A9 RID: 17577 RVA: 0x00074DB1 File Offset: 0x00072FB1
	public MothershipGetPlayerProgressionCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x060044AA RID: 17578 RVA: 0x00074DC0 File Offset: 0x00072FC0
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<GetProgressionTrackValuesForPlayerResponse> callbackPair = gchandle.Target as CallbackPair<GetProgressionTrackValuesForPlayerResponse>;
			if (wasSuccess)
			{
				GetProgressionTrackValuesForPlayerResponse obj = GetProgressionTrackValuesForPlayerResponse.FromMothershipResponse(response);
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
