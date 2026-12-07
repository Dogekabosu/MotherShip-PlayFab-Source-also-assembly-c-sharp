using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002BC RID: 700
	[Serializable]
	public class PlayerStatisticVersion : PlayFabBaseModel
	{
		// Token: 0x04000E92 RID: 3730
		public DateTime ActivationTime;

		// Token: 0x04000E93 RID: 3731
		public DateTime? DeactivationTime;

		// Token: 0x04000E94 RID: 3732
		public DateTime? ScheduledActivationTime;

		// Token: 0x04000E95 RID: 3733
		public DateTime? ScheduledDeactivationTime;

		// Token: 0x04000E96 RID: 3734
		public string StatisticName;

		// Token: 0x04000E97 RID: 3735
		public uint Version;
	}
}
