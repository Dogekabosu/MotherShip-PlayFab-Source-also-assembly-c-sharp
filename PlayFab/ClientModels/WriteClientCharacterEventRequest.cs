using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200034E RID: 846
	[Serializable]
	public class WriteClientCharacterEventRequest : PlayFabRequestCommon
	{
		// Token: 0x0400101C RID: 4124
		public Dictionary<string, object> Body;

		// Token: 0x0400101D RID: 4125
		public string CharacterId;

		// Token: 0x0400101E RID: 4126
		public string EventName;

		// Token: 0x0400101F RID: 4127
		public DateTime? Timestamp;
	}
}
