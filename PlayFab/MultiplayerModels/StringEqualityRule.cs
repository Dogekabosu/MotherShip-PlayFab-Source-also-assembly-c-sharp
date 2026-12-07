using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000110 RID: 272
	[Serializable]
	public class StringEqualityRule : PlayFabBaseModel
	{
		// Token: 0x0400068B RID: 1675
		public QueueRuleAttribute Attribute;

		// Token: 0x0400068C RID: 1676
		public AttributeNotSpecifiedBehavior AttributeNotSpecifiedBehavior;

		// Token: 0x0400068D RID: 1677
		public string DefaultAttributeValue;

		// Token: 0x0400068E RID: 1678
		public StringEqualityRuleExpansion Expansion;

		// Token: 0x0400068F RID: 1679
		public string Name;

		// Token: 0x04000690 RID: 1680
		public uint? SecondsUntilOptional;

		// Token: 0x04000691 RID: 1681
		public double Weight;
	}
}
