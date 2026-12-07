using System;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x0200005E RID: 94
	[Serializable]
	public class EntityPermissionStatement : PlayFabBaseModel
	{
		// Token: 0x0400044C RID: 1100
		public string Action;

		// Token: 0x0400044D RID: 1101
		public string Comment;

		// Token: 0x0400044E RID: 1102
		public object Condition;

		// Token: 0x0400044F RID: 1103
		public EffectType Effect;

		// Token: 0x04000450 RID: 1104
		public object Principal;

		// Token: 0x04000451 RID: 1105
		public string Resource;
	}
}
