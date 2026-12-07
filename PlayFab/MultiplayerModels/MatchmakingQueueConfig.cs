using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000F4 RID: 244
	[Serializable]
	public class MatchmakingQueueConfig : PlayFabBaseModel
	{
		// Token: 0x04000624 RID: 1572
		public string BuildId;

		// Token: 0x04000625 RID: 1573
		public List<DifferenceRule> DifferenceRules;

		// Token: 0x04000626 RID: 1574
		public List<MatchTotalRule> MatchTotalRules;

		// Token: 0x04000627 RID: 1575
		public uint MaxMatchSize;

		// Token: 0x04000628 RID: 1576
		public uint? MaxTicketSize;

		// Token: 0x04000629 RID: 1577
		public uint MinMatchSize;

		// Token: 0x0400062A RID: 1578
		public string Name;

		// Token: 0x0400062B RID: 1579
		public RegionSelectionRule RegionSelectionRule;

		// Token: 0x0400062C RID: 1580
		public bool ServerAllocationEnabled;

		// Token: 0x0400062D RID: 1581
		public List<SetIntersectionRule> SetIntersectionRules;

		// Token: 0x0400062E RID: 1582
		public StatisticsVisibilityToPlayers StatisticsVisibilityToPlayers;

		// Token: 0x0400062F RID: 1583
		public List<StringEqualityRule> StringEqualityRules;

		// Token: 0x04000630 RID: 1584
		public List<TeamDifferenceRule> TeamDifferenceRules;

		// Token: 0x04000631 RID: 1585
		public List<MatchmakingQueueTeam> Teams;

		// Token: 0x04000632 RID: 1586
		public TeamSizeBalanceRule TeamSizeBalanceRule;

		// Token: 0x04000633 RID: 1587
		public TeamTicketSizeSimilarityRule TeamTicketSizeSimilarityRule;
	}
}
