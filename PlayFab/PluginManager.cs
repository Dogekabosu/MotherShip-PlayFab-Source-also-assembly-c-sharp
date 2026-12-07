using System;
using System.Collections.Generic;
using PlayFab.Internal;
using PlayFab.Json;

namespace PlayFab
{
	// Token: 0x02000049 RID: 73
	public class PluginManager
	{
		// Token: 0x06000441 RID: 1089 RVA: 0x0001950F File Offset: 0x0001770F
		private PluginManager()
		{
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00019527 File Offset: 0x00017727
		public static T GetPlugin<T>(PluginContract contract, string instanceName = "") where T : IPlayFabPlugin
		{
			return (T)((object)PluginManager.Instance.GetPluginInternal(contract, instanceName));
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0001953A File Offset: 0x0001773A
		public static void SetPlugin(IPlayFabPlugin plugin, PluginContract contract, string instanceName = "")
		{
			PluginManager.Instance.SetPluginInternal(plugin, contract, instanceName);
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0001954C File Offset: 0x0001774C
		private IPlayFabPlugin GetPluginInternal(PluginContract contract, string instanceName)
		{
			PluginContractKey key = new PluginContractKey
			{
				_pluginContract = contract,
				_pluginName = instanceName
			};
			IPlayFabPlugin playFabPlugin;
			if (!this.plugins.TryGetValue(key, out playFabPlugin))
			{
				if (contract != PluginContract.PlayFab_Serializer)
				{
					if (contract != PluginContract.PlayFab_Transport)
					{
						throw new ArgumentException("This contract is not supported", "contract");
					}
					playFabPlugin = this.CreatePlayFabTransportPlugin();
				}
				else
				{
					playFabPlugin = this.CreatePlugin<SimpleJsonInstance>();
				}
				this.plugins[key] = playFabPlugin;
			}
			return playFabPlugin;
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x000195BC File Offset: 0x000177BC
		private void SetPluginInternal(IPlayFabPlugin plugin, PluginContract contract, string instanceName)
		{
			if (plugin == null)
			{
				throw new ArgumentNullException("plugin", "Plugin instance cannot be null");
			}
			PluginContractKey key = new PluginContractKey
			{
				_pluginContract = contract,
				_pluginName = instanceName
			};
			this.plugins[key] = plugin;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00019603 File Offset: 0x00017803
		private IPlayFabPlugin CreatePlugin<T>() where T : IPlayFabPlugin, new()
		{
			return (IPlayFabPlugin)Activator.CreateInstance(typeof(T));
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0001961C File Offset: 0x0001781C
		private ITransportPlugin CreatePlayFabTransportPlugin()
		{
			ITransportPlugin transportPlugin = null;
			if (PlayFabSettings.RequestType == WebRequestType.HttpWebRequest)
			{
				transportPlugin = new PlayFabWebRequest();
			}
			if (transportPlugin == null)
			{
				transportPlugin = new PlayFabUnityHttp();
			}
			return transportPlugin;
		}

		// Token: 0x0400041B RID: 1051
		private Dictionary<PluginContractKey, IPlayFabPlugin> plugins = new Dictionary<PluginContractKey, IPlayFabPlugin>(new PluginContractKeyComparator());

		// Token: 0x0400041C RID: 1052
		private static readonly PluginManager Instance = new PluginManager();
	}
}
