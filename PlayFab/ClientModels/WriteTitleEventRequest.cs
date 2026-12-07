using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000351 RID: 849
	[Serializable]
	public class WriteTitleEventRequest : PlayFabRequestCommon
	{
		// Token: 0x04001024 RID: 4132
		public Dictionary<string, object> Body;

		// Token: 0x04001025 RID: 4133
		public string EventName;

		// Token: 0x04001026 RID: 4134
		public DateTime? Timestamp;
	}
}
