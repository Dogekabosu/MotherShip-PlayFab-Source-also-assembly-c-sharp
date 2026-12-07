using System;
using System.Runtime.InteropServices;

// Token: 0x020001D9 RID: 473
public class OfferCatalogItem : IDisposable
{
	// Token: 0x06003512 RID: 13586 RVA: 0x0004A3EB File Offset: 0x000485EB
	internal OfferCatalogItem(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003513 RID: 13587 RVA: 0x0004A407 File Offset: 0x00048607
	internal static HandleRef getCPtr(OfferCatalogItem obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003514 RID: 13588 RVA: 0x0004A41E File Offset: 0x0004861E
	internal static HandleRef swigRelease(OfferCatalogItem obj)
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

	// Token: 0x06003515 RID: 13589 RVA: 0x0004A458 File Offset: 0x00048658
	~OfferCatalogItem()
	{
		this.Dispose(false);
	}

	// Token: 0x06003516 RID: 13590 RVA: 0x0004A488 File Offset: 0x00048688
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003517 RID: 13591 RVA: 0x0004A498 File Offset: 0x00048698
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_OfferCatalogItem(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000416 RID: 1046
	// (get) Token: 0x06003519 RID: 13593 RVA: 0x0004A52B File Offset: 0x0004872B
	// (set) Token: 0x06003518 RID: 13592 RVA: 0x0004A510 File Offset: 0x00048710
	public string offer_id
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferCatalogItem_offer_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferCatalogItem_offer_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000417 RID: 1047
	// (get) Token: 0x0600351B RID: 13595 RVA: 0x0004A560 File Offset: 0x00048760
	// (set) Token: 0x0600351A RID: 13594 RVA: 0x0004A545 File Offset: 0x00048745
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferCatalogItem_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferCatalogItem_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000418 RID: 1048
	// (get) Token: 0x0600351D RID: 13597 RVA: 0x0004A595 File Offset: 0x00048795
	// (set) Token: 0x0600351C RID: 13596 RVA: 0x0004A57A File Offset: 0x0004877A
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferCatalogItem_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferCatalogItem_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000419 RID: 1049
	// (get) Token: 0x0600351F RID: 13599 RVA: 0x0004A5CA File Offset: 0x000487CA
	// (set) Token: 0x0600351E RID: 13598 RVA: 0x0004A5AF File Offset: 0x000487AF
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferCatalogItem_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferCatalogItem_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700041A RID: 1050
	// (get) Token: 0x06003521 RID: 13601 RVA: 0x0004A5FF File Offset: 0x000487FF
	// (set) Token: 0x06003520 RID: 13600 RVA: 0x0004A5E4 File Offset: 0x000487E4
	public string transaction_id
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferCatalogItem_transaction_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferCatalogItem_transaction_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700041B RID: 1051
	// (get) Token: 0x06003523 RID: 13603 RVA: 0x0004A63C File Offset: 0x0004883C
	// (set) Token: 0x06003522 RID: 13602 RVA: 0x0004A619 File Offset: 0x00048819
	public OfferEntitlementMap bundle_pricing
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.OfferCatalogItem_bundle_pricing_get(this.swigCPtr);
			OfferEntitlementMap result = (intPtr == IntPtr.Zero) ? null : new OfferEntitlementMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferCatalogItem_bundle_pricing_set(this.swigCPtr, OfferEntitlementMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700041C RID: 1052
	// (get) Token: 0x06003525 RID: 13605 RVA: 0x0004A694 File Offset: 0x00048894
	// (set) Token: 0x06003524 RID: 13604 RVA: 0x0004A679 File Offset: 0x00048879
	public int discount_percent
	{
		get
		{
			int result = MothershipApiPINVOKE.OfferCatalogItem_discount_percent_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferCatalogItem_discount_percent_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700041D RID: 1053
	// (get) Token: 0x06003527 RID: 13607 RVA: 0x0004A6C9 File Offset: 0x000488C9
	// (set) Token: 0x06003526 RID: 13606 RVA: 0x0004A6AE File Offset: 0x000488AE
	public string created_time
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferCatalogItem_created_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferCatalogItem_created_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700041E RID: 1054
	// (get) Token: 0x06003529 RID: 13609 RVA: 0x0004A6FE File Offset: 0x000488FE
	// (set) Token: 0x06003528 RID: 13608 RVA: 0x0004A6E3 File Offset: 0x000488E3
	public string last_updated_time
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferCatalogItem_last_updated_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferCatalogItem_last_updated_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700041F RID: 1055
	// (get) Token: 0x0600352B RID: 13611 RVA: 0x0004A733 File Offset: 0x00048933
	// (set) Token: 0x0600352A RID: 13610 RVA: 0x0004A718 File Offset: 0x00048918
	public string subscription_catalog_item_id
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferCatalogItem_subscription_catalog_item_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferCatalogItem_subscription_catalog_item_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000420 RID: 1056
	// (get) Token: 0x0600352D RID: 13613 RVA: 0x0004A768 File Offset: 0x00048968
	// (set) Token: 0x0600352C RID: 13612 RVA: 0x0004A74D File Offset: 0x0004894D
	public bool sunset
	{
		get
		{
			bool result = MothershipApiPINVOKE.OfferCatalogItem_sunset_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferCatalogItem_sunset_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000421 RID: 1057
	// (get) Token: 0x0600352F RID: 13615 RVA: 0x0004A79D File Offset: 0x0004899D
	// (set) Token: 0x0600352E RID: 13614 RVA: 0x0004A782 File Offset: 0x00048982
	public string display_name
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferCatalogItem_display_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferCatalogItem_display_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000422 RID: 1058
	// (get) Token: 0x06003531 RID: 13617 RVA: 0x0004A7D2 File Offset: 0x000489D2
	// (set) Token: 0x06003530 RID: 13616 RVA: 0x0004A7B7 File Offset: 0x000489B7
	public string display_description
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferCatalogItem_display_description_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferCatalogItem_display_description_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003532 RID: 13618 RVA: 0x0004A7EC File Offset: 0x000489EC
	public bool ParseFromJson(SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t object_)
	{
		bool result = MothershipApiPINVOKE.OfferCatalogItem_ParseFromJson(this.swigCPtr, SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t.getCPtr(object_));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003533 RID: 13619 RVA: 0x0004A80C File Offset: 0x00048A0C
	public OfferCatalogItem() : this(MothershipApiPINVOKE.new_OfferCatalogItem(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000441 RID: 1089
	private HandleRef swigCPtr;

	// Token: 0x04000442 RID: 1090
	protected bool swigCMemOwn;

	// Token: 0x04000443 RID: 1091
	public static readonly string offer_id_name = MothershipApiPINVOKE.OfferCatalogItem_offer_id_name_get();

	// Token: 0x04000444 RID: 1092
	public static readonly string title_id_name = MothershipApiPINVOKE.OfferCatalogItem_title_id_name_get();

	// Token: 0x04000445 RID: 1093
	public static readonly string env_id_name = MothershipApiPINVOKE.OfferCatalogItem_env_id_name_get();

	// Token: 0x04000446 RID: 1094
	public static readonly string name_name = MothershipApiPINVOKE.OfferCatalogItem_name_name_get();

	// Token: 0x04000447 RID: 1095
	public static readonly string transaction_id_name = MothershipApiPINVOKE.OfferCatalogItem_transaction_id_name_get();

	// Token: 0x04000448 RID: 1096
	public static readonly string bundle_pricing_name = MothershipApiPINVOKE.OfferCatalogItem_bundle_pricing_name_get();

	// Token: 0x04000449 RID: 1097
	public static readonly string discount_percent_name = MothershipApiPINVOKE.OfferCatalogItem_discount_percent_name_get();

	// Token: 0x0400044A RID: 1098
	public static readonly string created_time_name = MothershipApiPINVOKE.OfferCatalogItem_created_time_name_get();

	// Token: 0x0400044B RID: 1099
	public static readonly string last_updated_time_name = MothershipApiPINVOKE.OfferCatalogItem_last_updated_time_name_get();

	// Token: 0x0400044C RID: 1100
	public static readonly string subscription_catalog_item_id_name = MothershipApiPINVOKE.OfferCatalogItem_subscription_catalog_item_id_name_get();

	// Token: 0x0400044D RID: 1101
	public static readonly string sunset_name = MothershipApiPINVOKE.OfferCatalogItem_sunset_name_get();
}
