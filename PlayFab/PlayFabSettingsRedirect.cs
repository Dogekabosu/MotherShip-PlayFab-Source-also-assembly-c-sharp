using System;

namespace PlayFab
{
	// Token: 0x02000040 RID: 64
	internal class PlayFabSettingsRedirect : PlayFabApiSettings
	{
		// Token: 0x06000402 RID: 1026 RVA: 0x00018BC1 File Offset: 0x00016DC1
		public PlayFabSettingsRedirect(Func<PlayFabSharedSettings> getSO)
		{
			this.GetSO = getSO;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x00018BD0 File Offset: 0x00016DD0
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x00018C00 File Offset: 0x00016E00
		public override string ProductionEnvironmentUrl
		{
			get
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (!(playFabSharedSettings == null))
				{
					return playFabSharedSettings.ProductionEnvironmentUrl;
				}
				return base.ProductionEnvironmentUrl;
			}
			set
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (playFabSharedSettings != null)
				{
					playFabSharedSettings.ProductionEnvironmentUrl = value;
				}
				base.ProductionEnvironmentUrl = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x00018C30 File Offset: 0x00016E30
		// (set) Token: 0x06000406 RID: 1030 RVA: 0x00018C60 File Offset: 0x00016E60
		internal override string VerticalName
		{
			get
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (!(playFabSharedSettings == null))
				{
					return playFabSharedSettings.VerticalName;
				}
				return base.VerticalName;
			}
			set
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (playFabSharedSettings != null)
				{
					playFabSharedSettings.VerticalName = value;
				}
				base.VerticalName = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x00018C90 File Offset: 0x00016E90
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x00018CC0 File Offset: 0x00016EC0
		public override string TitleId
		{
			get
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (!(playFabSharedSettings == null))
				{
					return playFabSharedSettings.TitleId;
				}
				return base.TitleId;
			}
			set
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (playFabSharedSettings != null)
				{
					playFabSharedSettings.TitleId = value;
				}
				base.TitleId = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x00018CF0 File Offset: 0x00016EF0
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x00018D20 File Offset: 0x00016F20
		public override string AdvertisingIdType
		{
			get
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (!(playFabSharedSettings == null))
				{
					return playFabSharedSettings.AdvertisingIdType;
				}
				return base.AdvertisingIdType;
			}
			set
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (playFabSharedSettings != null)
				{
					playFabSharedSettings.AdvertisingIdType = value;
				}
				base.AdvertisingIdType = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00018D50 File Offset: 0x00016F50
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x00018D80 File Offset: 0x00016F80
		public override string AdvertisingIdValue
		{
			get
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (!(playFabSharedSettings == null))
				{
					return playFabSharedSettings.AdvertisingIdValue;
				}
				return base.AdvertisingIdValue;
			}
			set
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (playFabSharedSettings != null)
				{
					playFabSharedSettings.AdvertisingIdValue = value;
				}
				base.AdvertisingIdValue = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x00018DB0 File Offset: 0x00016FB0
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x00018DE0 File Offset: 0x00016FE0
		public override bool DisableAdvertising
		{
			get
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (!(playFabSharedSettings == null))
				{
					return playFabSharedSettings.DisableAdvertising;
				}
				return base.DisableAdvertising;
			}
			set
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (playFabSharedSettings != null)
				{
					playFabSharedSettings.DisableAdvertising = value;
				}
				base.DisableAdvertising = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x00018E10 File Offset: 0x00017010
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x00018E40 File Offset: 0x00017040
		public override bool DisableDeviceInfo
		{
			get
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (!(playFabSharedSettings == null))
				{
					return playFabSharedSettings.DisableDeviceInfo;
				}
				return base.DisableDeviceInfo;
			}
			set
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (playFabSharedSettings != null)
				{
					playFabSharedSettings.DisableDeviceInfo = value;
				}
				base.DisableDeviceInfo = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x00018E70 File Offset: 0x00017070
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x00018EA0 File Offset: 0x000170A0
		public override bool DisableFocusTimeCollection
		{
			get
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (!(playFabSharedSettings == null))
				{
					return playFabSharedSettings.DisableFocusTimeCollection;
				}
				return base.DisableFocusTimeCollection;
			}
			set
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (playFabSharedSettings != null)
				{
					playFabSharedSettings.DisableFocusTimeCollection = value;
				}
				base.DisableFocusTimeCollection = value;
			}
		}

		// Token: 0x040003DF RID: 991
		private readonly Func<PlayFabSharedSettings> GetSO;
	}
}
