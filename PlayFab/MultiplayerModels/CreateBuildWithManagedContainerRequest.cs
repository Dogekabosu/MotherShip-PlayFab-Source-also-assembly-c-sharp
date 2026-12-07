using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000093 RID: 147
	[Serializable]
	public class CreateBuildWithManagedContainerRequest : PlayFabRequestCommon
	{
		// Token: 0x0400051E RID: 1310
		public string BuildName;

		// Token: 0x0400051F RID: 1311
		public ContainerFlavor? ContainerFlavor;

		// Token: 0x04000520 RID: 1312
		public List<AssetReferenceParams> GameAssetReferences;

		// Token: 0x04000521 RID: 1313
		public List<GameCertificateReferenceParams> GameCertificateReferences;

		// Token: 0x04000522 RID: 1314
		public string GameWorkingDirectory;

		// Token: 0x04000523 RID: 1315
		public InstrumentationConfiguration InstrumentationConfiguration;

		// Token: 0x04000524 RID: 1316
		public Dictionary<string, string> Metadata;

		// Token: 0x04000525 RID: 1317
		public int MultiplayerServerCountPerVm;

		// Token: 0x04000526 RID: 1318
		public List<Port> Ports;

		// Token: 0x04000527 RID: 1319
		public List<BuildRegionParams> RegionConfigurations;

		// Token: 0x04000528 RID: 1320
		public string StartMultiplayerServerCommand;

		// Token: 0x04000529 RID: 1321
		public AzureVmSize? VmSize;
	}
}
