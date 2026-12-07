using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000282 RID: 642
	[Serializable]
	public class LinkIOSDeviceIDRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D72 RID: 3442
		public string DeviceId;

		// Token: 0x04000D73 RID: 3443
		public string DeviceModel;

		// Token: 0x04000D74 RID: 3444
		public bool? ForceLink;

		// Token: 0x04000D75 RID: 3445
		public string OS;
	}
}
