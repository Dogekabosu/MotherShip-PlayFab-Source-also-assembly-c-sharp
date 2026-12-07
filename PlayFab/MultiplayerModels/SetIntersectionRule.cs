using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200010A RID: 266
	[Serializable]
	public class SetIntersectionRule : PlayFabBaseModel
	{
		// Token: 0x04000678 RID: 1656
		public QueueRuleAttribute Attribute;

		// Token: 0x04000679 RID: 1657
		public AttributeNotSpecifiedBehavior AttributeNotSpecifiedBehavior;

		// Token: 0x0400067A RID: 1658
		public CustomSetIntersectionRuleExpansion CustomExpansion;

		// Token: 0x0400067B RID: 1659
		public List<string> DefaultAttributeValue;

		// Token: 0x0400067C RID: 1660
		public LinearSetIntersectionRuleExpansion LinearExpansion;

		// Token: 0x0400067D RID: 1661
		public uint MinIntersectionSize;

		// Token: 0x0400067E RID: 1662
		public string Name;

		// Token: 0x0400067F RID: 1663
		public uint? SecondsUntilOptional;

		// Token: 0x04000680 RID: 1664
		public double Weight;
	}
}
