using System;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace PlayFab
{
	// Token: 0x02000042 RID: 66
	public class PlayFabDataGatherer
	{
		// Token: 0x06000419 RID: 1049 RVA: 0x00018F88 File Offset: 0x00017188
		public PlayFabDataGatherer()
		{
			this.ProductName = Application.productName;
			this.Version = Application.version;
			this.Company = Application.companyName;
			this.Platform = Application.platform;
			this.GraphicsMultiThreaded = SystemInfo.graphicsMultiThreaded;
			this.GraphicsType = SystemInfo.graphicsDeviceType;
			this.DataPath = Application.dataPath;
			this.PersistentDataPath = Application.persistentDataPath;
			this.StreamingAssetsPath = Application.streamingAssetsPath;
			this.TargetFrameRate = Application.targetFrameRate;
			this.UnityVersion = Application.unityVersion;
			this.DeviceModel = SystemInfo.deviceModel;
			this.DeviceType = SystemInfo.deviceType;
			this.DeviceUniqueId = PlayFabSettings.DeviceUniqueIdentifier;
			this.OperatingSystem = SystemInfo.operatingSystem;
			this.GraphicsDeviceId = SystemInfo.graphicsDeviceID;
			this.GraphicsDeviceName = SystemInfo.graphicsDeviceName;
			this.GraphicsMemorySize = SystemInfo.graphicsMemorySize;
			this.GraphicsShaderLevel = SystemInfo.graphicsShaderLevel;
			this.SystemMemorySize = SystemInfo.systemMemorySize;
			this.ProcessorCount = SystemInfo.processorCount;
			this.ProcessorFrequency = SystemInfo.processorFrequency;
			this.ProcessorType = SystemInfo.processorType;
			this.SupportsAccelerometer = SystemInfo.supportsAccelerometer;
			this.SupportsGyroscope = SystemInfo.supportsGyroscope;
			this.SupportsLocationService = SystemInfo.supportsLocationService;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x000190BC File Offset: 0x000172BC
		public string GenerateReport()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Logging System Info: ========================================\n");
			foreach (FieldInfo fieldInfo in base.GetType().GetTypeInfo().GetFields())
			{
				string arg = fieldInfo.GetValue(this).ToString();
				stringBuilder.AppendFormat("System Info - {0}: {1}\n", fieldInfo.Name, arg);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040003E5 RID: 997
		public string ProductName;

		// Token: 0x040003E6 RID: 998
		public string ProductBundle;

		// Token: 0x040003E7 RID: 999
		public string Version;

		// Token: 0x040003E8 RID: 1000
		public string Company;

		// Token: 0x040003E9 RID: 1001
		public RuntimePlatform Platform;

		// Token: 0x040003EA RID: 1002
		public bool GraphicsMultiThreaded;

		// Token: 0x040003EB RID: 1003
		public GraphicsDeviceType GraphicsType;

		// Token: 0x040003EC RID: 1004
		public string DataPath;

		// Token: 0x040003ED RID: 1005
		public string PersistentDataPath;

		// Token: 0x040003EE RID: 1006
		public string StreamingAssetsPath;

		// Token: 0x040003EF RID: 1007
		public int TargetFrameRate;

		// Token: 0x040003F0 RID: 1008
		public string UnityVersion;

		// Token: 0x040003F1 RID: 1009
		public bool RunInBackground;

		// Token: 0x040003F2 RID: 1010
		public string DeviceModel;

		// Token: 0x040003F3 RID: 1011
		public DeviceType DeviceType;

		// Token: 0x040003F4 RID: 1012
		public string DeviceUniqueId;

		// Token: 0x040003F5 RID: 1013
		public string OperatingSystem;

		// Token: 0x040003F6 RID: 1014
		public int GraphicsDeviceId;

		// Token: 0x040003F7 RID: 1015
		public string GraphicsDeviceName;

		// Token: 0x040003F8 RID: 1016
		public int GraphicsMemorySize;

		// Token: 0x040003F9 RID: 1017
		public int GraphicsShaderLevel;

		// Token: 0x040003FA RID: 1018
		public int SystemMemorySize;

		// Token: 0x040003FB RID: 1019
		public int ProcessorCount;

		// Token: 0x040003FC RID: 1020
		public int ProcessorFrequency;

		// Token: 0x040003FD RID: 1021
		public string ProcessorType;

		// Token: 0x040003FE RID: 1022
		public bool SupportsAccelerometer;

		// Token: 0x040003FF RID: 1023
		public bool SupportsGyroscope;

		// Token: 0x04000400 RID: 1024
		public bool SupportsLocationService;
	}
}
