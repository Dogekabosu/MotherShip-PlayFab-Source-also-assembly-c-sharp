using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000319 RID: 793
	[Serializable]
	public class UnlinkXboxAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x04000F7E RID: 3966
		[Obsolete("No longer available", true)]
		public string XboxToken;
	}
}
