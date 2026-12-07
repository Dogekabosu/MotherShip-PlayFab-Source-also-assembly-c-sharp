using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000094 RID: 148
	[Serializable]
	public class CreateBuildWithManagedContainerResponse : PlayFabResultCommon
	{
		// Token: 0x0400052A RID: 1322
		public string BuildId;

		// Token: 0x0400052B RID: 1323
		public string BuildName;

		// Token: 0x0400052C RID: 1324
		public ContainerFlavor? ContainerFlavor;

		// Token: 0x0400052D RID: 1325
		public DateTime? CreationTime;

		// Token: 0x0400052E RID: 1326
		public List<AssetReference> GameAssetReferences;

		// Token: 0x0400052F RID: 1327
		public List<GameCertificateReference> GameCertificateReferences;

		// Token: 0x04000530 RID: 1328
		public string GameWorkingDirectory;

		// Token: 0x04000531 RID: 1329
		public InstrumentationConfiguration InstrumentationConfiguration;

		// Token: 0x04000532 RID: 1330
		public Dictionary<string, string> Metadata;

		// Token: 0x04000533 RID: 1331
		public int MultiplayerServerCountPerVm;

		// Token: 0x04000534 RID: 1332
		public string OsPlatform;

		// Token: 0x04000535 RID: 1333
		public List<Port> Ports;

		// Token: 0x04000536 RID: 1334
		public List<BuildRegion> RegionConfigurations;

		// Token: 0x04000537 RID: 1335
		public string ServerType;

		// Token: 0x04000538 RID: 1336
		public string StartMultiplayerServerCommand;

		// Token: 0x04000539 RID: 1337
		public AzureVmSize? VmSize;
	}
}
