using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000092 RID: 146
	[Serializable]
	public class CreateBuildWithCustomContainerResponse : PlayFabResultCommon
	{
		// Token: 0x0400050F RID: 1295
		public string BuildId;

		// Token: 0x04000510 RID: 1296
		public string BuildName;

		// Token: 0x04000511 RID: 1297
		public ContainerFlavor? ContainerFlavor;

		// Token: 0x04000512 RID: 1298
		public string ContainerRunCommand;

		// Token: 0x04000513 RID: 1299
		public DateTime? CreationTime;

		// Token: 0x04000514 RID: 1300
		public ContainerImageReference CustomGameContainerImage;

		// Token: 0x04000515 RID: 1301
		public List<AssetReference> GameAssetReferences;

		// Token: 0x04000516 RID: 1302
		public List<GameCertificateReference> GameCertificateReferences;

		// Token: 0x04000517 RID: 1303
		public Dictionary<string, string> Metadata;

		// Token: 0x04000518 RID: 1304
		public int MultiplayerServerCountPerVm;

		// Token: 0x04000519 RID: 1305
		public string OsPlatform;

		// Token: 0x0400051A RID: 1306
		public List<Port> Ports;

		// Token: 0x0400051B RID: 1307
		public List<BuildRegion> RegionConfigurations;

		// Token: 0x0400051C RID: 1308
		public string ServerType;

		// Token: 0x0400051D RID: 1309
		public AzureVmSize? VmSize;
	}
}
