using System;
using System.Runtime.InteropServices;

// Token: 0x0200004F RID: 79
public class CreateOfferCatalogItemResponse : MothershipResponse
{
	// Token: 0x06000423 RID: 1059 RVA: 0x0000DECA File Offset: 0x0000C0CA
	internal CreateOfferCatalogItemResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateOfferCatalogItemResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000424 RID: 1060 RVA: 0x0000DEE6 File Offset: 0x0000C0E6
	internal static HandleRef getCPtr(CreateOfferCatalogItemResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000425 RID: 1061 RVA: 0x0000DEFD File Offset: 0x0000C0FD
	internal static HandleRef swigRelease(CreateOfferCatalogItemResponse obj)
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

	// Token: 0x06000426 RID: 1062 RVA: 0x0000DF34 File Offset: 0x0000C134
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateOfferCatalogItemResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000427 RID: 1063 RVA: 0x0000DFB4 File Offset: 0x0000C1B4
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000428 RID: 1064 RVA: 0x0000DFD0 File Offset: 0x0000C1D0
	public static CreateOfferCatalogItemResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		CreateOfferCatalogItemResponse result = (intPtr == IntPtr.Zero) ? null : new CreateOfferCatalogItemResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700009B RID: 155
	// (get) Token: 0x0600042A RID: 1066 RVA: 0x0000E028 File Offset: 0x0000C228
	// (set) Token: 0x06000429 RID: 1065 RVA: 0x0000E00D File Offset: 0x0000C20D
	public string offer_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_offer_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferCatalogItemResponse_offer_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700009C RID: 156
	// (get) Token: 0x0600042C RID: 1068 RVA: 0x0000E05D File Offset: 0x0000C25D
	// (set) Token: 0x0600042B RID: 1067 RVA: 0x0000E042 File Offset: 0x0000C242
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferCatalogItemResponse_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700009D RID: 157
	// (get) Token: 0x0600042E RID: 1070 RVA: 0x0000E092 File Offset: 0x0000C292
	// (set) Token: 0x0600042D RID: 1069 RVA: 0x0000E077 File Offset: 0x0000C277
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferCatalogItemResponse_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700009E RID: 158
	// (get) Token: 0x06000430 RID: 1072 RVA: 0x0000E0C7 File Offset: 0x0000C2C7
	// (set) Token: 0x0600042F RID: 1071 RVA: 0x0000E0AC File Offset: 0x0000C2AC
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferCatalogItemResponse_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700009F RID: 159
	// (get) Token: 0x06000432 RID: 1074 RVA: 0x0000E0FC File Offset: 0x0000C2FC
	// (set) Token: 0x06000431 RID: 1073 RVA: 0x0000E0E1 File Offset: 0x0000C2E1
	public string transaction_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_transaction_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferCatalogItemResponse_transaction_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000A0 RID: 160
	// (get) Token: 0x06000434 RID: 1076 RVA: 0x0000E138 File Offset: 0x0000C338
	// (set) Token: 0x06000433 RID: 1075 RVA: 0x0000E116 File Offset: 0x0000C316
	public OfferEntitlementMap bundle_pricing
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_bundle_pricing_get(this.swigCPtr);
			OfferEntitlementMap result = (intPtr == IntPtr.Zero) ? null : new OfferEntitlementMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferCatalogItemResponse_bundle_pricing_set(this.swigCPtr, OfferEntitlementMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000A1 RID: 161
	// (get) Token: 0x06000436 RID: 1078 RVA: 0x0000E190 File Offset: 0x0000C390
	// (set) Token: 0x06000435 RID: 1077 RVA: 0x0000E175 File Offset: 0x0000C375
	public int discount_percent
	{
		get
		{
			int result = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_discount_percent_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferCatalogItemResponse_discount_percent_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000A2 RID: 162
	// (get) Token: 0x06000438 RID: 1080 RVA: 0x0000E1C5 File Offset: 0x0000C3C5
	// (set) Token: 0x06000437 RID: 1079 RVA: 0x0000E1AA File Offset: 0x0000C3AA
	public string created_time
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_created_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferCatalogItemResponse_created_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000A3 RID: 163
	// (get) Token: 0x0600043A RID: 1082 RVA: 0x0000E1FA File Offset: 0x0000C3FA
	// (set) Token: 0x06000439 RID: 1081 RVA: 0x0000E1DF File Offset: 0x0000C3DF
	public string last_updated_time
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_last_updated_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferCatalogItemResponse_last_updated_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x0600043C RID: 1084 RVA: 0x0000E22F File Offset: 0x0000C42F
	// (set) Token: 0x0600043B RID: 1083 RVA: 0x0000E214 File Offset: 0x0000C414
	public bool sunset
	{
		get
		{
			bool result = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_sunset_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateOfferCatalogItemResponse_sunset_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600043D RID: 1085 RVA: 0x0000E249 File Offset: 0x0000C449
	public CreateOfferCatalogItemResponse() : this(MothershipApiPINVOKE.new_CreateOfferCatalogItemResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040000C1 RID: 193
	private HandleRef swigCPtr;

	// Token: 0x040000C2 RID: 194
	public static readonly string offer_id_name = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_offer_id_name_get();

	// Token: 0x040000C3 RID: 195
	public static readonly string title_id_name = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_title_id_name_get();

	// Token: 0x040000C4 RID: 196
	public static readonly string env_id_name = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_env_id_name_get();

	// Token: 0x040000C5 RID: 197
	public static readonly string name_name = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_name_name_get();

	// Token: 0x040000C6 RID: 198
	public static readonly string transaction_id_name = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_transaction_id_name_get();

	// Token: 0x040000C7 RID: 199
	public static readonly string bundle_pricing_name = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_bundle_pricing_name_get();

	// Token: 0x040000C8 RID: 200
	public static readonly string discount_percent_name = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_discount_percent_name_get();

	// Token: 0x040000C9 RID: 201
	public static readonly string created_time_name = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_created_time_name_get();

	// Token: 0x040000CA RID: 202
	public static readonly string last_updated_time_name = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_last_updated_time_name_get();

	// Token: 0x040000CB RID: 203
	public static readonly string sunset_name = MothershipApiPINVOKE.CreateOfferCatalogItemResponse_sunset_name_get();
}
