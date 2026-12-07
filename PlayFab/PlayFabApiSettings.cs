using System;
using System.Collections.Generic;

namespace PlayFab
{
	// Token: 0x0200003F RID: 63
	public class PlayFabApiSettings
	{
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x00018AF9 File Offset: 0x00016CF9
		public virtual Dictionary<string, string> RequestGetParams
		{
			get
			{
				return this._requestGetParams;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00018B01 File Offset: 0x00016D01
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x00018B09 File Offset: 0x00016D09
		public virtual string ProductionEnvironmentUrl
		{
			get
			{
				return this._ProductionEnvironmentUrl;
			}
			set
			{
				this._ProductionEnvironmentUrl = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00018B12 File Offset: 0x00016D12
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x00018B1A File Offset: 0x00016D1A
		public virtual string TitleId { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x00018B23 File Offset: 0x00016D23
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x00018B2B File Offset: 0x00016D2B
		internal virtual string VerticalName { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00018B34 File Offset: 0x00016D34
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x00018B3C File Offset: 0x00016D3C
		public virtual string AdvertisingIdType { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00018B45 File Offset: 0x00016D45
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x00018B4D File Offset: 0x00016D4D
		public virtual string AdvertisingIdValue { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x00018B56 File Offset: 0x00016D56
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x00018B5E File Offset: 0x00016D5E
		public virtual bool DisableAdvertising { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x00018B67 File Offset: 0x00016D67
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x00018B6F File Offset: 0x00016D6F
		public virtual bool DisableDeviceInfo { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x00018B78 File Offset: 0x00016D78
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x00018B80 File Offset: 0x00016D80
		public virtual bool DisableFocusTimeCollection { get; set; }

		// Token: 0x06000400 RID: 1024 RVA: 0x00018B89 File Offset: 0x00016D89
		public virtual string GetFullUrl(string apiCall, Dictionary<string, string> getParams)
		{
			return PlayFabSettings.GetFullUrl(apiCall, getParams, this);
		}

		// Token: 0x040003D6 RID: 982
		private string _ProductionEnvironmentUrl = "playfabapi.com";

		// Token: 0x040003D7 RID: 983
		public readonly Dictionary<string, string> _requestGetParams = new Dictionary<string, string>
		{
			{
				"sdk",
				"UnitySDK-2.87.200602"
			}
		};
	}
}
