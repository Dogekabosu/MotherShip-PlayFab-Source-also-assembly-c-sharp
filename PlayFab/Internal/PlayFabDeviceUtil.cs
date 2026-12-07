using System;
using System.Collections.Generic;
using PlayFab.ClientModels;
using PlayFab.SharedModels;
using UnityEngine;

namespace PlayFab.Internal
{
	// Token: 0x020001BD RID: 445
	public static class PlayFabDeviceUtil
	{
		// Token: 0x0600062C RID: 1580 RVA: 0x0001C994 File Offset: 0x0001AB94
		private static void DoAttributeInstall(PlayFabApiSettings settings, IPlayFabInstanceApi instanceApi)
		{
			if (!PlayFabDeviceUtil._needsAttribution || settings.DisableAdvertising)
			{
				return;
			}
			AttributeInstallRequest attributeInstallRequest = new AttributeInstallRequest();
			string advertisingIdType = settings.AdvertisingIdType;
			if (!(advertisingIdType == "Adid"))
			{
				if (advertisingIdType == "Idfa")
				{
					attributeInstallRequest.Idfa = settings.AdvertisingIdValue;
				}
			}
			else
			{
				attributeInstallRequest.Adid = settings.AdvertisingIdValue;
			}
			PlayFabClientInstanceAPI playFabClientInstanceAPI = instanceApi as PlayFabClientInstanceAPI;
			if (playFabClientInstanceAPI != null)
			{
				playFabClientInstanceAPI.AttributeInstall(attributeInstallRequest, new Action<AttributeInstallResult>(PlayFabDeviceUtil.OnAttributeInstall), null, settings, null);
				return;
			}
			PlayFabClientAPI.AttributeInstall(attributeInstallRequest, new Action<AttributeInstallResult>(PlayFabDeviceUtil.OnAttributeInstall), null, settings, null);
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0001CA2A File Offset: 0x0001AC2A
		private static void OnAttributeInstall(AttributeInstallResult result)
		{
			PlayFabApiSettings playFabApiSettings = (PlayFabApiSettings)result.CustomData;
			playFabApiSettings.AdvertisingIdType += "_Successful";
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0001CA4C File Offset: 0x0001AC4C
		private static void SendDeviceInfoToPlayFab(PlayFabApiSettings settings, IPlayFabInstanceApi instanceApi)
		{
			if (settings.DisableDeviceInfo || !PlayFabDeviceUtil._gatherDeviceInfo)
			{
				return;
			}
			ISerializerPlugin plugin = PluginManager.GetPlugin<ISerializerPlugin>(PluginContract.PlayFab_Serializer, "");
			DeviceInfoRequest request = new DeviceInfoRequest
			{
				Info = plugin.DeserializeObject<Dictionary<string, object>>(plugin.SerializeObject(new PlayFabDataGatherer()))
			};
			PlayFabClientInstanceAPI playFabClientInstanceAPI = instanceApi as PlayFabClientInstanceAPI;
			if (playFabClientInstanceAPI != null)
			{
				playFabClientInstanceAPI.ReportDeviceInfo(request, null, new Action<PlayFabError>(PlayFabDeviceUtil.OnGatherFail), settings, null);
				return;
			}
			PlayFabClientAPI.ReportDeviceInfo(request, null, new Action<PlayFabError>(PlayFabDeviceUtil.OnGatherFail), settings, null);
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0001CAC8 File Offset: 0x0001ACC8
		private static void OnGatherFail(PlayFabError error)
		{
			Debug.Log("OnGatherFail: " + error.GenerateErrorReport());
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x0001CAE0 File Offset: 0x0001ACE0
		public static void OnPlayFabLogin(PlayFabResultCommon result, PlayFabApiSettings settings, IPlayFabInstanceApi instanceApi)
		{
			LoginResult loginResult = result as LoginResult;
			RegisterPlayFabUserResult registerPlayFabUserResult = result as RegisterPlayFabUserResult;
			if (loginResult == null && registerPlayFabUserResult == null)
			{
				return;
			}
			UserSettings settingsForUser = null;
			string playFabId = null;
			string entityId = null;
			string entityType = null;
			if (loginResult != null)
			{
				settingsForUser = loginResult.SettingsForUser;
				playFabId = loginResult.PlayFabId;
				if (loginResult.EntityToken != null)
				{
					entityId = loginResult.EntityToken.Entity.Id;
					entityType = loginResult.EntityToken.Entity.Type;
				}
			}
			else if (registerPlayFabUserResult != null)
			{
				settingsForUser = registerPlayFabUserResult.SettingsForUser;
				playFabId = registerPlayFabUserResult.PlayFabId;
				if (registerPlayFabUserResult.EntityToken != null)
				{
					entityId = registerPlayFabUserResult.EntityToken.Entity.Id;
					entityType = registerPlayFabUserResult.EntityToken.Entity.Type;
				}
			}
			PlayFabDeviceUtil._OnPlayFabLogin(settingsForUser, playFabId, entityId, entityType, settings, instanceApi);
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0001CB98 File Offset: 0x0001AD98
		private static void _OnPlayFabLogin(UserSettings settingsForUser, string playFabId, string entityId, string entityType, PlayFabApiSettings settings, IPlayFabInstanceApi instanceApi)
		{
			PlayFabDeviceUtil._needsAttribution = (PlayFabDeviceUtil._gatherDeviceInfo = (PlayFabDeviceUtil._gatherScreenTime = false));
			if (settingsForUser != null)
			{
				PlayFabDeviceUtil._needsAttribution = settingsForUser.NeedsAttribution;
				PlayFabDeviceUtil._gatherDeviceInfo = settingsForUser.GatherDeviceInfo;
				PlayFabDeviceUtil._gatherScreenTime = settingsForUser.GatherFocusInfo;
			}
			if (settings.AdvertisingIdType != null && settings.AdvertisingIdValue != null)
			{
				PlayFabDeviceUtil.DoAttributeInstall(settings, instanceApi);
			}
			else
			{
				PlayFabDeviceUtil.GetAdvertIdFromUnity(settings, instanceApi);
			}
			PlayFabDeviceUtil.SendDeviceInfoToPlayFab(settings, instanceApi);
			if (!string.IsNullOrEmpty(entityId) && !string.IsNullOrEmpty(entityType) && PlayFabDeviceUtil._gatherScreenTime)
			{
				PlayFabHttp.InitializeScreenTimeTracker(entityId, entityType, playFabId);
				return;
			}
			settings.DisableFocusTimeCollection = true;
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0001CC32 File Offset: 0x0001AE32
		private static void GetAdvertIdFromUnity(PlayFabApiSettings settings, IPlayFabInstanceApi instanceApi)
		{
		}

		// Token: 0x040009BC RID: 2492
		private static bool _needsAttribution;

		// Token: 0x040009BD RID: 2493
		private static bool _gatherDeviceInfo;

		// Token: 0x040009BE RID: 2494
		private static bool _gatherScreenTime;
	}
}
