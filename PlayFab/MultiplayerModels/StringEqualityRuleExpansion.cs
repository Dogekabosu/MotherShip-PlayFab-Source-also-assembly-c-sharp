using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000111 RID: 273
	[Serializable]
	public class StringEqualityRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x04000692 RID: 1682
		public List<bool> EnabledOverrides;

		// Token: 0x04000693 RID: 1683
		public uint SecondsBetweenExpansions;
	}
}
