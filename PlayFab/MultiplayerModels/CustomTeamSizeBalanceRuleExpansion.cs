using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000A1 RID: 161
	[Serializable]
	public class CustomTeamSizeBalanceRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x0400055B RID: 1371
		public List<OverrideUnsignedInt> DifferenceOverrides;

		// Token: 0x0400055C RID: 1372
		public uint SecondsBetweenExpansions;
	}
}
