using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001E6 RID: 486
	[Serializable]
	public class CharacterInventory : PlayFabBaseModel
	{
		// Token: 0x04000A57 RID: 2647
		public string CharacterId;

		// Token: 0x04000A58 RID: 2648
		public List<ItemInstance> Inventory;
	}
}
