using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000091 RID: 145
	[Serializable]
	public class CreateBuildWithCustomContainerRequest : PlayFabRequestCommon
	{
		// Token: 0x04000504 RID: 1284
		public string BuildName;

		// Token: 0x04000505 RID: 1285
		public ContainerFlavor? ContainerFlavor;

		// Token: 0x04000506 RID: 1286
		public ContainerImageReference ContainerImageReference;

		// Token: 0x04000507 RID: 1287
		public string ContainerRunCommand;

		// Token: 0x04000508 RID: 1288
		public List<AssetReferenceParams> GameAssetReferences;

		// Token: 0x04000509 RID: 1289
		public List<GameCertificateReferenceParams> GameCertificateReferences;

		// Token: 0x0400050A RID: 1290
		public Dictionary<string, string> Metadata;

		// Token: 0x0400050B RID: 1291
		public int MultiplayerServerCountPerVm;

		// Token: 0x0400050C RID: 1292
		public List<Port> Ports;

		// Token: 0x0400050D RID: 1293
		public List<BuildRegionParams> RegionConfigurations;

		// Token: 0x0400050E RID: 1294
		public AzureVmSize? VmSize;
	}
}
