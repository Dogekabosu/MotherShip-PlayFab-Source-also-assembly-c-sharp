using System;
using System.Runtime.InteropServices;

// Token: 0x02000015 RID: 21
public class AutomationCreateSubscriptionCatalogItemRequest : MothershipRequest
{
	// Token: 0x0600018B RID: 395 RVA: 0x00006074 File Offset: 0x00004274
	internal AutomationCreateSubscriptionCatalogItemRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600018C RID: 396 RVA: 0x00006090 File Offset: 0x00004290
	internal static HandleRef getCPtr(AutomationCreateSubscriptionCatalogItemRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600018D RID: 397 RVA: 0x000060A7 File Offset: 0x000042A7
	internal static HandleRef swigRelease(AutomationCreateSubscriptionCatalogItemRequest obj)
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

	// Token: 0x0600018E RID: 398 RVA: 0x000060E0 File Offset: 0x000042E0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AutomationCreateSubscriptionCatalogItemRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600018F RID: 399 RVA: 0x00006160 File Offset: 0x00004360
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000039 RID: 57
	// (get) Token: 0x06000191 RID: 401 RVA: 0x0000619B File Offset: 0x0000439B
	// (set) Token: 0x06000190 RID: 400 RVA: 0x00006180 File Offset: 0x00004380
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700003A RID: 58
	// (get) Token: 0x06000193 RID: 403 RVA: 0x000061D0 File Offset: 0x000043D0
	// (set) Token: 0x06000192 RID: 402 RVA: 0x000061B5 File Offset: 0x000043B5
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700003B RID: 59
	// (get) Token: 0x06000195 RID: 405 RVA: 0x00006205 File Offset: 0x00004405
	// (set) Token: 0x06000194 RID: 404 RVA: 0x000061EA File Offset: 0x000043EA
	public string external_service_name
	{
		get
		{
			string result = MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemRequest_external_service_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemRequest_external_service_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700003C RID: 60
	// (get) Token: 0x06000197 RID: 407 RVA: 0x0000623A File Offset: 0x0000443A
	// (set) Token: 0x06000196 RID: 406 RVA: 0x0000621F File Offset: 0x0000441F
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemRequest_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemRequest_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700003D RID: 61
	// (get) Token: 0x06000199 RID: 409 RVA: 0x00006274 File Offset: 0x00004474
	// (set) Token: 0x06000198 RID: 408 RVA: 0x00006254 File Offset: 0x00004454
	public SubscriptionPricingVector pricing_and_terms
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemRequest_pricing_and_terms_get(this.swigCPtr);
			SubscriptionPricingVector result = (intPtr == IntPtr.Zero) ? null : new SubscriptionPricingVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemRequest_pricing_and_terms_set(this.swigCPtr, SubscriptionPricingVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700003E RID: 62
	// (get) Token: 0x0600019B RID: 411 RVA: 0x000062CC File Offset: 0x000044CC
	// (set) Token: 0x0600019A RID: 410 RVA: 0x000062B1 File Offset: 0x000044B1
	public string sku
	{
		get
		{
			string result = MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemRequest_sku_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemRequest_sku_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600019C RID: 412 RVA: 0x000062E6 File Offset: 0x000044E6
	public AutomationCreateSubscriptionCatalogItemRequest() : this(MothershipApiPINVOKE.new_AutomationCreateSubscriptionCatalogItemRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000039 RID: 57
	private HandleRef swigCPtr;
}
