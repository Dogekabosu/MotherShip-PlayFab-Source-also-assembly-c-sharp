using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200008A RID: 138
	[Serializable]
	public class Certificate : PlayFabBaseModel
	{
		// Token: 0x040004F1 RID: 1265
		public string Base64EncodedValue;

		// Token: 0x040004F2 RID: 1266
		public string Name;

		// Token: 0x040004F3 RID: 1267
		public string Password;
	}
}
