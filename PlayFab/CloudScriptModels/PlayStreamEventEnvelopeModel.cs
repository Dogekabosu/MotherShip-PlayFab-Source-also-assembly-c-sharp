using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001AB RID: 427
	[Serializable]
	public class PlayStreamEventEnvelopeModel : PlayFabBaseModel
	{
		// Token: 0x04000980 RID: 2432
		public string EntityId;

		// Token: 0x04000981 RID: 2433
		public string EntityType;

		// Token: 0x04000982 RID: 2434
		public string EventData;

		// Token: 0x04000983 RID: 2435
		public string EventName;

		// Token: 0x04000984 RID: 2436
		public string EventNamespace;

		// Token: 0x04000985 RID: 2437
		public string EventSettings;
	}
}
