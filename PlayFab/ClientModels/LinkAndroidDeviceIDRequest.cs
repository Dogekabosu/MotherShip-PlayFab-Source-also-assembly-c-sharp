using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000274 RID: 628
	[Serializable]
	public class LinkAndroidDeviceIDRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D5A RID: 3418
		public string AndroidDevice;

		// Token: 0x04000D5B RID: 3419
		public string AndroidDeviceId;

		// Token: 0x04000D5C RID: 3420
		public bool? ForceLink;

		// Token: 0x04000D5D RID: 3421
		public string OS;
	}
}
