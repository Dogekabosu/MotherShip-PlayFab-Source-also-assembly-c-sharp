using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000A9 RID: 169
	[Serializable]
	public class DifferenceRule : PlayFabBaseModel
	{
		// Token: 0x04000568 RID: 1384
		public QueueRuleAttribute Attribute;

		// Token: 0x04000569 RID: 1385
		public AttributeNotSpecifiedBehavior AttributeNotSpecifiedBehavior;

		// Token: 0x0400056A RID: 1386
		public CustomDifferenceRuleExpansion CustomExpansion;

		// Token: 0x0400056B RID: 1387
		public double? DefaultAttributeValue;

		// Token: 0x0400056C RID: 1388
		public double Difference;

		// Token: 0x0400056D RID: 1389
		public LinearDifferenceRuleExpansion LinearExpansion;

		// Token: 0x0400056E RID: 1390
		public AttributeMergeFunction MergeFunction;

		// Token: 0x0400056F RID: 1391
		public string Name;

		// Token: 0x04000570 RID: 1392
		public uint? SecondsUntilOptional;

		// Token: 0x04000571 RID: 1393
		public double Weight;
	}
}
