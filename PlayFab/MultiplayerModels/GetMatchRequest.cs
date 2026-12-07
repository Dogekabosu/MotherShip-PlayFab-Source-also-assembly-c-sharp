using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000BD RID: 189
	[Serializable]
	public class GetMatchRequest : PlayFabRequestCommon
	{
		// Token: 0x040005A7 RID: 1447
		public bool EscapeObject;

		// Token: 0x040005A8 RID: 1448
		public string MatchId;

		// Token: 0x040005A9 RID: 1449
		public string QueueName;

		// Token: 0x040005AA RID: 1450
		public bool ReturnMemberAttributes;
	}
}
