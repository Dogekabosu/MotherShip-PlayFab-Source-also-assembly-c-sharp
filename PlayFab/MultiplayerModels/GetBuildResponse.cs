using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000B6 RID: 182
	[Serializable]
	public class GetBuildResponse : PlayFabResultCommon
	{
		// Token: 0x04000583 RID: 1411
		public string BuildId;

		// Token: 0x04000584 RID: 1412
		public string BuildName;

		// Token: 0x04000585 RID: 1413
		public string BuildStatus;

		// Token: 0x04000586 RID: 1414
		public ContainerFlavor? ContainerFlavor;

		// Token: 0x04000587 RID: 1415
		public string ContainerRunCommand;

		// Token: 0x04000588 RID: 1416
		public DateTime? CreationTime;

		// Token: 0x04000589 RID: 1417
		public ContainerImageReference CustomGameContainerImage;

		// Token: 0x0400058A RID: 1418
		public List<AssetReference> GameAssetReferences;

		// Token: 0x0400058B RID: 1419
		public List<GameCertificateReference> GameCertificateReferences;

		// Token: 0x0400058C RID: 1420
		public InstrumentationConfiguration InstrumentationConfiguration;

		// Token: 0x0400058D RID: 1421
		public Dictionary<string, string> Metadata;

		// Token: 0x0400058E RID: 1422
		public int MultiplayerServerCountPerVm;

		// Token: 0x0400058F RID: 1423
		public string OsPlatform;

		// Token: 0x04000590 RID: 1424
		public List<Port> Ports;

		// Token: 0x04000591 RID: 1425
		public List<BuildRegion> RegionConfigurations;

		// Token: 0x04000592 RID: 1426
		public string ServerType;

		// Token: 0x04000593 RID: 1427
		public string StartMultiplayerServerCommand;

		// Token: 0x04000594 RID: 1428
		public AzureVmSize? VmSize;
	}
}
