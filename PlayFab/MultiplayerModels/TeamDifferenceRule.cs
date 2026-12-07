using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000112 RID: 274
	[Serializable]
	public class TeamDifferenceRule : PlayFabBaseModel
	{
		// Token: 0x04000694 RID: 1684
		public QueueRuleAttribute Attribute;

		// Token: 0x04000695 RID: 1685
		public CustomTeamDifferenceRuleExpansion CustomExpansion;

		// Token: 0x04000696 RID: 1686
		public double DefaultAttributeValue;

		// Token: 0x04000697 RID: 1687
		public double Difference;

		// Token: 0x04000698 RID: 1688
		public LinearTeamDifferenceRuleExpansion LinearExpansion;

		// Token: 0x04000699 RID: 1689
		public string Name;

		// Token: 0x0400069A RID: 1690
		public uint? SecondsUntilOptional;
	}
}
