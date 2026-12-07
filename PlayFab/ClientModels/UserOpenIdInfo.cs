using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000339 RID: 825
	[Serializable]
	public class UserOpenIdInfo : PlayFabBaseModel
	{
		// Token: 0x04000FCA RID: 4042
		public string ConnectionId;

		// Token: 0x04000FCB RID: 4043
		public string Issuer;

		// Token: 0x04000FCC RID: 4044
		public string Subject;
	}
}
