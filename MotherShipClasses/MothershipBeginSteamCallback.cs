using System;
using System.Runtime.InteropServices;

// Token: 0x020002D4 RID: 724
public class MothershipBeginSteamCallback : PlayerSteamBeginLoginResponseCompleteDelegateWrapper
{
	// Token: 0x06004441 RID: 17473 RVA: 0x000731E1 File Offset: 0x000713E1
	public MothershipBeginSteamCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x06004442 RID: 17474 RVA: 0x000731F0 File Offset: 0x000713F0
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<PlayerSteamBeginLoginResponse> callbackPair = gchandle.Target as CallbackPair<PlayerSteamBeginLoginResponse>;
			if (wasSuccess)
			{
				PlayerSteamBeginLoginResponse obj = PlayerSteamBeginLoginResponse.FromMothershipResponse(response);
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
