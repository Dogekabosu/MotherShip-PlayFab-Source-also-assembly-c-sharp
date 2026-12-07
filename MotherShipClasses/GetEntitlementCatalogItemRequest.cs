using System;
using System.Runtime.InteropServices;

// Token: 0x020000BF RID: 191
public class GetEntitlementCatalogItemRequest : MothershipRequest
{
	// Token: 0x060008F5 RID: 2293 RVA: 0x0001CA9B File Offset: 0x0001AC9B
	internal GetEntitlementCatalogItemRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetEntitlementCatalogItemRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060008F6 RID: 2294 RVA: 0x0001CAB7 File Offset: 0x0001ACB7
	internal static HandleRef getCPtr(GetEntitlementCatalogItemRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060008F7 RID: 2295 RVA: 0x0001CACE File Offset: 0x0001ACCE
	internal static HandleRef swigRelease(GetEntitlementCatalogItemRequest obj)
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

	// Token: 0x060008F8 RID: 2296 RVA: 0x0001CB08 File Offset: 0x0001AD08
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetEntitlementCatalogItemRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060008F9 RID: 2297 RVA: 0x0001CB88 File Offset: 0x0001AD88
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.GetEntitlementCatalogItemRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000155 RID: 341
	// (get) Token: 0x060008FB RID: 2299 RVA: 0x0001CBC3 File Offset: 0x0001ADC3
	// (set) Token: 0x060008FA RID: 2298 RVA: 0x0001CBA8 File Offset: 0x0001ADA8
	public string titleId
	{
		get
		{
			string entitlementCatalogItemRequest_titleId_get = MothershipApiPINVOKE.GetEntitlementCatalogItemRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return entitlementCatalogItemRequest_titleId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetEntitlementCatalogItemRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000156 RID: 342
	// (get) Token: 0x060008FD RID: 2301 RVA: 0x0001CBF8 File Offset: 0x0001ADF8
	// (set) Token: 0x060008FC RID: 2300 RVA: 0x0001CBDD File Offset: 0x0001ADDD
	public string envId
	{
		get
		{
			string entitlementCatalogItemRequest_envId_get = MothershipApiPINVOKE.GetEntitlementCatalogItemRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return entitlementCatalogItemRequest_envId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetEntitlementCatalogItemRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000157 RID: 343
	// (get) Token: 0x060008FF RID: 2303 RVA: 0x0001CC2D File Offset: 0x0001AE2D
	// (set) Token: 0x060008FE RID: 2302 RVA: 0x0001CC12 File Offset: 0x0001AE12
	public string entitlementId
	{
		get
		{
			string entitlementCatalogItemRequest_entitlementId_get = MothershipApiPINVOKE.GetEntitlementCatalogItemRequest_entitlementId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return entitlementCatalogItemRequest_entitlementId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetEntitlementCatalogItemRequest_entitlementId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000900 RID: 2304 RVA: 0x0001CC47 File Offset: 0x0001AE47
	public GetEntitlementCatalogItemRequest() : this(MothershipApiPINVOKE.new_GetEntitlementCatalogItemRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001C9 RID: 457
	private HandleRef swigCPtr;
}
