using System;
using System.Runtime.InteropServices;

// Token: 0x02000251 RID: 593
public class SubscriptionCatalogItem : IDisposable
{
	// Token: 0x06003CAE RID: 15534 RVA: 0x0005EACB File Offset: 0x0005CCCB
	internal SubscriptionCatalogItem(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003CAF RID: 15535 RVA: 0x0005EAE7 File Offset: 0x0005CCE7
	internal static HandleRef getCPtr(SubscriptionCatalogItem obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003CB0 RID: 15536 RVA: 0x0005EAFE File Offset: 0x0005CCFE
	internal static HandleRef swigRelease(SubscriptionCatalogItem obj)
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

	// Token: 0x06003CB1 RID: 15537 RVA: 0x0005EB38 File Offset: 0x0005CD38
	~SubscriptionCatalogItem()
	{
		this.Dispose(false);
	}

	// Token: 0x06003CB2 RID: 15538 RVA: 0x0005EB68 File Offset: 0x0005CD68
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003CB3 RID: 15539 RVA: 0x0005EB78 File Offset: 0x0005CD78
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SubscriptionCatalogItem(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000550 RID: 1360
	// (get) Token: 0x06003CB5 RID: 15541 RVA: 0x0005EC0B File Offset: 0x0005CE0B
	// (set) Token: 0x06003CB4 RID: 15540 RVA: 0x0005EBF0 File Offset: 0x0005CDF0
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.SubscriptionCatalogItem_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SubscriptionCatalogItem_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000551 RID: 1361
	// (get) Token: 0x06003CB7 RID: 15543 RVA: 0x0005EC40 File Offset: 0x0005CE40
	// (set) Token: 0x06003CB6 RID: 15542 RVA: 0x0005EC25 File Offset: 0x0005CE25
	public string created_time
	{
		get
		{
			string result = MothershipApiPINVOKE.SubscriptionCatalogItem_created_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SubscriptionCatalogItem_created_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000552 RID: 1362
	// (get) Token: 0x06003CB9 RID: 15545 RVA: 0x0005EC75 File Offset: 0x0005CE75
	// (set) Token: 0x06003CB8 RID: 15544 RVA: 0x0005EC5A File Offset: 0x0005CE5A
	public string last_updated_time
	{
		get
		{
			string result = MothershipApiPINVOKE.SubscriptionCatalogItem_last_updated_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SubscriptionCatalogItem_last_updated_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000553 RID: 1363
	// (get) Token: 0x06003CBB RID: 15547 RVA: 0x0005ECB0 File Offset: 0x0005CEB0
	// (set) Token: 0x06003CBA RID: 15546 RVA: 0x0005EC8F File Offset: 0x0005CE8F
	public SubscriptionPricingVector pricing_and_terms
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.SubscriptionCatalogItem_pricing_and_terms_get(this.swigCPtr);
			SubscriptionPricingVector result = (intPtr == IntPtr.Zero) ? null : new SubscriptionPricingVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SubscriptionCatalogItem_pricing_and_terms_set(this.swigCPtr, SubscriptionPricingVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000554 RID: 1364
	// (get) Token: 0x06003CBD RID: 15549 RVA: 0x0005ED08 File Offset: 0x0005CF08
	// (set) Token: 0x06003CBC RID: 15548 RVA: 0x0005ECED File Offset: 0x0005CEED
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.SubscriptionCatalogItem_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SubscriptionCatalogItem_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000555 RID: 1365
	// (get) Token: 0x06003CBF RID: 15551 RVA: 0x0005ED3D File Offset: 0x0005CF3D
	// (set) Token: 0x06003CBE RID: 15550 RVA: 0x0005ED22 File Offset: 0x0005CF22
	public string sku
	{
		get
		{
			string result = MothershipApiPINVOKE.SubscriptionCatalogItem_sku_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SubscriptionCatalogItem_sku_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000556 RID: 1366
	// (get) Token: 0x06003CC1 RID: 15553 RVA: 0x0005ED72 File Offset: 0x0005CF72
	// (set) Token: 0x06003CC0 RID: 15552 RVA: 0x0005ED57 File Offset: 0x0005CF57
	public string external_service_name
	{
		get
		{
			string result = MothershipApiPINVOKE.SubscriptionCatalogItem_external_service_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SubscriptionCatalogItem_external_service_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000557 RID: 1367
	// (get) Token: 0x06003CC3 RID: 15555 RVA: 0x0005EDA7 File Offset: 0x0005CFA7
	// (set) Token: 0x06003CC2 RID: 15554 RVA: 0x0005ED8C File Offset: 0x0005CF8C
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.SubscriptionCatalogItem_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SubscriptionCatalogItem_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000558 RID: 1368
	// (get) Token: 0x06003CC5 RID: 15557 RVA: 0x0005EDDC File Offset: 0x0005CFDC
	// (set) Token: 0x06003CC4 RID: 15556 RVA: 0x0005EDC1 File Offset: 0x0005CFC1
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.SubscriptionCatalogItem_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SubscriptionCatalogItem_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003CC6 RID: 15558 RVA: 0x0005EDF6 File Offset: 0x0005CFF6
	public bool ParseFromString(string string_)
	{
		bool result = MothershipApiPINVOKE.SubscriptionCatalogItem_ParseFromString(this.swigCPtr, string_);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003CC7 RID: 15559 RVA: 0x0005EE11 File Offset: 0x0005D011
	public bool ParseFromJson(SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t object_)
	{
		bool result = MothershipApiPINVOKE.SubscriptionCatalogItem_ParseFromJson(this.swigCPtr, SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t.getCPtr(object_));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003CC8 RID: 15560 RVA: 0x0005EE31 File Offset: 0x0005D031
	public SubscriptionCatalogItem() : this(MothershipApiPINVOKE.new_SubscriptionCatalogItem(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000542 RID: 1346
	private HandleRef swigCPtr;

	// Token: 0x04000543 RID: 1347
	protected bool swigCMemOwn;
}
