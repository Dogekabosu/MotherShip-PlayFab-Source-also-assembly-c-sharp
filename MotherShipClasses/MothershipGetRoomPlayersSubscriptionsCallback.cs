using System;
using System.Runtime.InteropServices;

// Token: 0x020002DB RID: 731
public class MothershipGetRoomPlayersSubscriptionsCallback : ClientGetBulkSubscriptionsCompleteDelegateWrapper
{
	// Token: 0x06004482 RID: 17538 RVA: 0x0007455D File Offset: 0x0007275D
	public MothershipGetRoomPlayersSubscriptionsCallback()
	{
		this.swigCMemOwn = false;
	}

	// Token: 0x06004483 RID: 17539 RVA: 0x0007456C File Offset: 0x0007276C
	public override void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		if (userData != IntPtr.Zero)
		{
			GCHandle gchandle = (GCHandle)userData;
			CallbackPair<BulkGetSubscriptionsResponse> callbackPair = gchandle.Target as CallbackPair<BulkGetSubscriptionsResponse>;
			if (wasSuccess)
			{
				BulkGetSubscriptionsResponse obj = BulkGetSubscriptionsResponse.FromMothershipResponse(response);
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
