using System;
using System.Runtime.InteropServices;

// Token: 0x020002EE RID: 750
public class MothershipGetUserDataCallback : GetUserDataCompleteClientDelegateWrapper
{
	// Token: 0x060044B0 RID: 17584 RVA: 0x00074F44 File Offset: 0x00073144
	public MothershipGetUserDataCallback(MothershipClientApiClient clientApiClient) : base(clientApiClient)
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x060044B1 RID: 17585 RVA: 0x00074F54 File Offset: 0x00073154
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<MothershipUserData> callbackPair = gchandle.Target as CallbackPair<MothershipUserData>;
			if (wasSuccess)
			{
				GetUserDataResponse obj = GetUserDataResponse.FromMothershipResponse(response);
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
