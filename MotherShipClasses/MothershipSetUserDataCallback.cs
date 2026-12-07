using System;
using System.Runtime.InteropServices;

// Token: 0x020002EF RID: 751
public class MothershipSetUserDataCallback : SetUserDataCompleteClientDelegateWrapper
{
	// Token: 0x060044B2 RID: 17586 RVA: 0x00074FB5 File Offset: 0x000731B5
	public MothershipSetUserDataCallback(MothershipClientApiClient clientApiClient) : base(clientApiClient)
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x060044B3 RID: 17587 RVA: 0x00074FC8 File Offset: 0x000731C8
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<SetUserDataResponse> callbackPair = gchandle.Target as CallbackPair<SetUserDataResponse>;
			if (wasSuccess)
			{
				SetUserDataResponse obj = SetUserDataResponse.FromMothershipResponse(response);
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
