using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200007F RID: 127
	[Serializable]
	public class BuildSelectionCriterion : PlayFabBaseModel
	{
		// Token: 0x040004DF RID: 1247
		public Dictionary<string, uint> BuildWeightDistribution;
	}
}
