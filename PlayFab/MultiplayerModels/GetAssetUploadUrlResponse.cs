using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000B3 RID: 179
	[Serializable]
	public class GetAssetUploadUrlResponse : PlayFabResultCommon
	{
		// Token: 0x0400057F RID: 1407
		public string AssetUploadUrl;

		// Token: 0x04000580 RID: 1408
		public string FileName;
	}
}
