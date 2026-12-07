using System;
using System.Runtime.InteropServices;

// Token: 0x02000250 RID: 592
public class Subscription : IDisposable
{
	// Token: 0x06003C83 RID: 15491 RVA: 0x0005E5CC File Offset: 0x0005C7CC
	internal Subscription(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003C84 RID: 15492 RVA: 0x0005E5E8 File Offset: 0x0005C7E8
	internal static HandleRef getCPtr(Subscription obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003C85 RID: 15493 RVA: 0x0005E5FF File Offset: 0x0005C7FF
	internal static HandleRef swigRelease(Subscription obj)
	{
		if (obj == null)
		{
			return new HandleRef(null, IntPtr.Zero);
		}
		if (!obj.swigCMemOwn)
		{
			throw new ApplicationException("Cannot release ownership as memory is not owned");
		}
		HandleRef result = obj.swigCPtr;
		obj.swigCMemOwn = false;
		obj.Dispose();
		return result;
	}

	// Token: 0x06003C86 RID: 15494 RVA: 0x0005E638 File Offset: 0x0005C838
	~Subscription()
	{
		this.Dispose(false);
	}

	// Token: 0x06003C87 RID: 15495 RVA: 0x0005E668 File Offset: 0x0005C868
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003C88 RID: 15496 RVA: 0x0005E678 File Offset: 0x0005C878
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_Subscription(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x1700053F RID: 1343
	// (get) Token: 0x06003C8A RID: 15498 RVA: 0x0005E70B File Offset: 0x0005C90B
	// (set) Token: 0x06003C89 RID: 15497 RVA: 0x0005E6F0 File Offset: 0x0005C8F0
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.Subscription_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.Subscription_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000540 RID: 1344
	// (get) Token: 0x06003C8C RID: 15500 RVA: 0x0005E740 File Offset: 0x0005C940
	// (set) Token: 0x06003C8B RID: 15499 RVA: 0x0005E725 File Offset: 0x0005C925
	public string earliest_start_date
	{
		get
		{
			string result = MothershipApiPINVOKE.Subscription_earliest_start_date_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.Subscription_earliest_start_date_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000541 RID: 1345
	// (get) Token: 0x06003C8E RID: 15502 RVA: 0x0005E775 File Offset: 0x0005C975
	// (set) Token: 0x06003C8D RID: 15501 RVA: 0x0005E75A File Offset: 0x0005C95A
	public string current_sub_start_date
	{
		get
		{
			string result = MothershipApiPINVOKE.Subscription_current_sub_start_date_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.Subscription_current_sub_start_date_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000542 RID: 1346
	// (get) Token: 0x06003C90 RID: 15504 RVA: 0x0005E7AA File Offset: 0x0005C9AA
	// (set) Token: 0x06003C8F RID: 15503 RVA: 0x0005E78F File Offset: 0x0005C98F
	public string most_recent_billing_cycle_start_date
	{
		get
		{
			string result = MothershipApiPINVOKE.Subscription_most_recent_billing_cycle_start_date_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.Subscription_most_recent_billing_cycle_start_date_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000543 RID: 1347
	// (get) Token: 0x06003C92 RID: 15506 RVA: 0x0005E7DF File Offset: 0x0005C9DF
	// (set) Token: 0x06003C91 RID: 15505 RVA: 0x0005E7C4 File Offset: 0x0005C9C4
	public string most_recent_billing_cycle_end_date
	{
		get
		{
			string result = MothershipApiPINVOKE.Subscription_most_recent_billing_cycle_end_date_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.Subscription_most_recent_billing_cycle_end_date_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000544 RID: 1348
	// (get) Token: 0x06003C94 RID: 15508 RVA: 0x0005E814 File Offset: 0x0005CA14
	// (set) Token: 0x06003C93 RID: 15507 RVA: 0x0005E7F9 File Offset: 0x0005C9F9
	public int total_lifetime_seconds
	{
		get
		{
			int result = MothershipApiPINVOKE.Subscription_total_lifetime_seconds_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.Subscription_total_lifetime_seconds_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000545 RID: 1349
	// (get) Token: 0x06003C96 RID: 15510 RVA: 0x0005E849 File Offset: 0x0005CA49
	// (set) Token: 0x06003C95 RID: 15509 RVA: 0x0005E82E File Offset: 0x0005CA2E
	public string total_lifetime_seconds_last_update_date
	{
		get
		{
			string result = MothershipApiPINVOKE.Subscription_total_lifetime_seconds_last_update_date_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.Subscription_total_lifetime_seconds_last_update_date_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000546 RID: 1350
	// (get) Token: 0x06003C98 RID: 15512 RVA: 0x0005E87E File Offset: 0x0005CA7E
	// (set) Token: 0x06003C97 RID: 15511 RVA: 0x0005E863 File Offset: 0x0005CA63
	public bool is_active
	{
		get
		{
			bool result = MothershipApiPINVOKE.Subscription_is_active_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.Subscription_is_active_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000547 RID: 1351
	// (get) Token: 0x06003C9A RID: 15514 RVA: 0x0005E8B3 File Offset: 0x0005CAB3
	// (set) Token: 0x06003C99 RID: 15513 RVA: 0x0005E898 File Offset: 0x0005CA98
	public bool is_cancelling
	{
		get
		{
			bool result = MothershipApiPINVOKE.Subscription_is_cancelling_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.Subscription_is_cancelling_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000548 RID: 1352
	// (get) Token: 0x06003C9C RID: 15516 RVA: 0x0005E8E8 File Offset: 0x0005CAE8
	// (set) Token: 0x06003C9B RID: 15515 RVA: 0x0005E8CD File Offset: 0x0005CACD
	public string sku
	{
		get
		{
			string result = MothershipApiPINVOKE.Subscription_sku_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.Subscription_sku_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000549 RID: 1353
	// (get) Token: 0x06003C9E RID: 15518 RVA: 0x0005E91D File Offset: 0x0005CB1D
	// (set) Token: 0x06003C9D RID: 15517 RVA: 0x0005E902 File Offset: 0x0005CB02
	public string mothership_player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.Subscription_mothership_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.Subscription_mothership_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700054A RID: 1354
	// (get) Token: 0x06003CA0 RID: 15520 RVA: 0x0005E952 File Offset: 0x0005CB52
	// (set) Token: 0x06003C9F RID: 15519 RVA: 0x0005E937 File Offset: 0x0005CB37
	public string trial_version
	{
		get
		{
			string result = MothershipApiPINVOKE.Subscription_trial_version_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.Subscription_trial_version_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700054B RID: 1355
	// (get) Token: 0x06003CA2 RID: 15522 RVA: 0x0005E987 File Offset: 0x0005CB87
	// (set) Token: 0x06003CA1 RID: 15521 RVA: 0x0005E96C File Offset: 0x0005CB6C
	public string external_service_name
	{
		get
		{
			string result = MothershipApiPINVOKE.Subscription_external_service_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.Subscription_external_service_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700054C RID: 1356
	// (get) Token: 0x06003CA4 RID: 15524 RVA: 0x0005E9BC File Offset: 0x0005CBBC
	// (set) Token: 0x06003CA3 RID: 15523 RVA: 0x0005E9A1 File Offset: 0x0005CBA1
	public string ref_id
	{
		get
		{
			string result = MothershipApiPINVOKE.Subscription_ref_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.Subscription_ref_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700054D RID: 1357
	// (get) Token: 0x06003CA6 RID: 15526 RVA: 0x0005E9F1 File Offset: 0x0005CBF1
	// (set) Token: 0x06003CA5 RID: 15525 RVA: 0x0005E9D6 File Offset: 0x0005CBD6
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.Subscription_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.Subscription_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700054E RID: 1358
	// (get) Token: 0x06003CA8 RID: 15528 RVA: 0x0005EA26 File Offset: 0x0005CC26
	// (set) Token: 0x06003CA7 RID: 15527 RVA: 0x0005EA0B File Offset: 0x0005CC0B
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.Subscription_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.Subscription_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700054F RID: 1359
	// (get) Token: 0x06003CAA RID: 15530 RVA: 0x0005EA5B File Offset: 0x0005CC5B
	// (set) Token: 0x06003CA9 RID: 15529 RVA: 0x0005EA40 File Offset: 0x0005CC40
	public string subscription_catalog_item_id
	{
		get
		{
			string result = MothershipApiPINVOKE.Subscription_subscription_catalog_item_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.Subscription_subscription_catalog_item_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003CAB RID: 15531 RVA: 0x0005EA75 File Offset: 0x0005CC75
	public bool ParseFromString(string string_)
	{
		bool result = MothershipApiPINVOKE.Subscription_ParseFromString(this.swigCPtr, string_);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003CAC RID: 15532 RVA: 0x0005EA90 File Offset: 0x0005CC90
	public bool ParseFromJson(SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t object_)
	{
		bool result = MothershipApiPINVOKE.Subscription_ParseFromJson(this.swigCPtr, SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t.getCPtr(object_));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003CAD RID: 15533 RVA: 0x0005EAB0 File Offset: 0x0005CCB0
	public Subscription() : this(MothershipApiPINVOKE.new_Subscription(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000540 RID: 1344
	private HandleRef swigCPtr;

	// Token: 0x04000541 RID: 1345
	protected bool swigCMemOwn;
}
