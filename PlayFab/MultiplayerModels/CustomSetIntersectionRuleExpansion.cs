using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200009F RID: 159
	[Serializable]
	public class CustomSetIntersectionRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x04000557 RID: 1367
		public List<OverrideUnsignedInt> MinIntersectionSizeOverrides;

		// Token: 0x04000558 RID: 1368
		public uint SecondsBetweenExpansions;
	}
}
