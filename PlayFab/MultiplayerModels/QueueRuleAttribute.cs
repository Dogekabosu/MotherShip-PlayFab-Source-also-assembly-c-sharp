using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000100 RID: 256
	[Serializable]
	public class QueueRuleAttribute : PlayFabBaseModel
	{
		// Token: 0x04000655 RID: 1621
		public string Path;

		// Token: 0x04000656 RID: 1622
		public AttributeSource Source;
	}
}
