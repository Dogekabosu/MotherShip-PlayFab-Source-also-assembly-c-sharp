using System;
using System.Runtime.InteropServices;

// Token: 0x020002D1 RID: 721
public class MothershipAuthCallback : LoginCompleteDelegateWrapper
{
	// Token: 0x0600443B RID: 17467 RVA: 0x00073054 File Offset: 0x00071254
	public MothershipAuthCallback(MothershipClientApiClient clientApiClient) : base(clientApiClient)
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x0600443C RID: 17468 RVA: 0x00073064 File Offset: 0x00071264
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<LoginResponse> callbackPair = gchandle.Target as CallbackPair<LoginResponse>;
			if (wasSuccess)
			{
				LoginResponse loginResponse = LoginResponse.FromMothershipResponse(response);
				long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
				if (loginResponse.ExpirationTime - num < 890000L)
				{
					callbackPair.errorCallback(new MothershipError
					{
						Name = "Authentication Failed",
						Message = "Your system clock has drifted too far into the future. Correct it, then restart the game.",
						MothershipErrorCode = "",
						StatusCode = 400
					}, 400);
				}
				else
				{
					MothershipClientContext.MothershipId = loginResponse.MothershipPlayerId;
					MothershipClientContext.Token = loginResponse.Token;
					callbackPair.successCallback(loginResponse);
				}
			}
			else
			{
				callbackPair.errorCallback(error, response.statusCode);
			}
			gchandle.Free();
		}
	}
}
