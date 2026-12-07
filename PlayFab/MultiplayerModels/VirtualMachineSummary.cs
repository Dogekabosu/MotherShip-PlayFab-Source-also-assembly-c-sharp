using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200011C RID: 284
	[Serializable]
	public class VirtualMachineSummary : PlayFabBaseModel
	{
		// Token: 0x040006B1 RID: 1713
		public string HealthStatus;

		// Token: 0x040006B2 RID: 1714
		public string State;

		// Token: 0x040006B3 RID: 1715
		public string VmId;
	}
}
