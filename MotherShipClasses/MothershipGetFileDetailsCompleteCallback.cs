using System;
using System.Runtime.InteropServices;

// Token: 0x020002E4 RID: 740
public class MothershipGetFileDetailsCompleteCallback : GetFileCompleteClientDelegateWrapper
{
	// Token: 0x06004494 RID: 17556 RVA: 0x0007494D File Offset: 0x00072B4D
	public MothershipGetFileDetailsCompleteCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x06004495 RID: 17557 RVA: 0x0007495C File Offset: 0x00072B5C
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<SharedDownloadableFileResult> callbackPair = gchandle.Target as CallbackPair<SharedDownloadableFileResult>;
			if (wasSuccess)
			{
				SharedDownloadableFileResult obj = SharedDownloadableFileResult.FromMothershipResponse(response);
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
