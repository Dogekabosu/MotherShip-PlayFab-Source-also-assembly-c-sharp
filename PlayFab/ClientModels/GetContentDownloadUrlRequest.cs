using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200021C RID: 540
	[Serializable]
	public class GetContentDownloadUrlRequest : PlayFabRequestCommon
	{
		// Token: 0x04000C8F RID: 3215
		public string HttpMethod;

		// Token: 0x04000C90 RID: 3216
		public string Key;

		// Token: 0x04000C91 RID: 3217
		public bool? ThruCDN;
	}
}
