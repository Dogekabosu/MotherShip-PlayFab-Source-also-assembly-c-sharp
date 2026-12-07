using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000074 RID: 116
	[Serializable]
	public class AssetSummary : PlayFabBaseModel
	{
		// Token: 0x04000489 RID: 1161
		public string FileName;

		// Token: 0x0400048A RID: 1162
		public Dictionary<string, string> Metadata;
	}
}
