using System;
using System.Runtime.InteropServices;

// Token: 0x0200004E RID: 78
public class CreateOfferCatalogItemRequest : MothershipRequest
{
	// Token: 0x0600040E RID: 1038 RVA: 0x0000DBD4 File Offset: 0x0000BDD4
	internal CreateOfferCatalogItemRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateOfferCatalogItemRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600040F RID: 1039 RVA: 0x0000DBF0 File Offset: 0x0000BDF0
	internal static HandleRef getCPtr(CreateOfferCatalogItemRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000410 RID: 1040 RVA: 0x0000DC07 File Offset: 0x0000BE07
	internal static HandleRef swigRelease(CreateOfferCatalogItemRequest obj)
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

	// Token: 0x06000411 RID: 1041 RVA: 0x0000DC40 File Offset: 0x0000BE40
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateOfferCatalogItemRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000412 RID: 1042 RVA: 0x0000DCC0 File Offset: 0x0000BEC0
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateOfferCatalogItemRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000094 RID: 148
	// (get) Token: 0x06000414 RID: 1044 RVA: 0x0000DCFB File Offset: 0x0000BEFB
	// (set) Token: 0x06000413 RID: 1043 RVA: 0x0000DCE0 File Offset: 0x0000BEE0
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferCatalogItemRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferCatalogItemRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000095 RID: 149
	// (get) Token: 0x06000416 RID: 1046 RVA: 0x0000DD30 File Offset: 0x0000BF30
	// (set) Token: 0x06000415 RID: 1045 RVA: 0x0000DD15 File Offset: 0x0000BF15
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferCatalogItemRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferCatalogItemRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000096 RID: 150
	// (get) Token: 0x06000418 RID: 1048 RVA: 0x0000DD65 File Offset: 0x0000BF65
	// (set) Token: 0x06000417 RID: 1047 RVA: 0x0000DD4A File Offset: 0x0000BF4A
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferCatalogItemRequest_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferCatalogItemRequest_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000097 RID: 151
	// (get) Token: 0x0600041A RID: 1050 RVA: 0x0000DD9A File Offset: 0x0000BF9A
	// (set) Token: 0x06000419 RID: 1049 RVA: 0x0000DD7F File Offset: 0x0000BF7F
	public string transaction_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferCatalogItemRequest_transaction_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferCatalogItemRequest_transaction_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000098 RID: 152
	// (get) Token: 0x0600041C RID: 1052 RVA: 0x0000DDD4 File Offset: 0x0000BFD4
	// (set) Token: 0x0600041B RID: 1051 RVA: 0x0000DDB4 File Offset: 0x0000BFB4
	public OfferEntitlementMap bundle_pricing
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.CreateOfferCatalogItemRequest_bundle_pricing_get(this.swigCPtr);
			OfferEntitlementMap result = (intPtr == IntPtr.Zero) ? null : new OfferEntitlementMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferCatalogItemRequest_bundle_pricing_set(this.swigCPtr, OfferEntitlementMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000099 RID: 153
	// (get) Token: 0x0600041E RID: 1054 RVA: 0x0000DE2C File Offset: 0x0000C02C
	// (set) Token: 0x0600041D RID: 1053 RVA: 0x0000DE11 File Offset: 0x0000C011
	public string subscription_catalog_item_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferCatalogItemRequest_subscription_catalog_item_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferCatalogItemRequest_subscription_catalog_item_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700009A RID: 154
	// (get) Token: 0x06000420 RID: 1056 RVA: 0x0000DE61 File Offset: 0x0000C061
	// (set) Token: 0x0600041F RID: 1055 RVA: 0x0000DE46 File Offset: 0x0000C046
	public int discount_percent
	{
		get
		{
			int result = MothershipApiPINVOKE.CreateOfferCatalogItemRequest_discount_percent_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferCatalogItemRequest_discount_percent_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000421 RID: 1057 RVA: 0x0000DE7B File Offset: 0x0000C07B
	public CreateOfferCatalogItemRequest() : this(MothershipApiPINVOKE.new_CreateOfferCatalogItemRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040000BB RID: 187
	private HandleRef swigCPtr;

	// Token: 0x040000BC RID: 188
	public static readonly string name_name = MothershipApiPINVOKE.CreateOfferCatalogItemRequest_name_name_get();

	// Token: 0x040000BD RID: 189
	public static readonly string transaction_id_name = MothershipApiPINVOKE.CreateOfferCatalogItemRequest_transaction_id_name_get();

	// Token: 0x040000BE RID: 190
	public static readonly string bundle_pricing_name = MothershipApiPINVOKE.CreateOfferCatalogItemRequest_bundle_pricing_name_get();

	// Token: 0x040000BF RID: 191
	public static readonly string discount_percent_name = MothershipApiPINVOKE.CreateOfferCatalogItemRequest_discount_percent_name_get();

	// Token: 0x040000C0 RID: 192
	public static readonly string subscription_catalog_item_id_name = MothershipApiPINVOKE.CreateOfferCatalogItemRequest_subscription_catalog_item_id_name_get();
}
