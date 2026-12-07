using System;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000060 RID: 96
	[Serializable]
	public class EntityProfileFileMetadata : PlayFabBaseModel
	{
		// Token: 0x04000460 RID: 1120
		public string Checksum;

		// Token: 0x04000461 RID: 1121
		public string FileName;

		// Token: 0x04000462 RID: 1122
		public DateTime LastModified;

		// Token: 0x04000463 RID: 1123
		public int Size;
	}
}
