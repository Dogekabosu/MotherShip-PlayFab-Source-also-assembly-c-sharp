using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200034F RID: 847
	[Serializable]
	public class WriteClientPlayerEventRequest : PlayFabRequestCommon
	{
		// Token: 0x04001020 RID: 4128
		public Dictionary<string, object> Body;

		// Token: 0x04001021 RID: 4129
		public string EventName;

		// Token: 0x04001022 RID: 4130
		public DateTime? Timestamp;
	}
}
