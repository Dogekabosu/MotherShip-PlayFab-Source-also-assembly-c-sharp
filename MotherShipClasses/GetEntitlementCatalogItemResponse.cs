using System;
using System.Runtime.InteropServices;

// Token: 0x020000C0 RID: 192
public class GetEntitlementCatalogItemResponse : MothershipResponse
{
	// Token: 0x06000901 RID: 2305 RVA: 0x0001CC62 File Offset: 0x0001AE62
	internal GetEntitlementCatalogItemResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetEntitlementCatalogItemResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000902 RID: 2306 RVA: 0x0001CC7E File Offset: 0x0001AE7E
	internal static HandleRef getCPtr(GetEntitlementCatalogItemResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000903 RID: 2307 RVA: 0x0001CC95 File Offset: 0x0001AE95
	internal static HandleRef swigRelease(GetEntitlementCatalogItemResponse obj)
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

	// Token: 0x06000904 RID: 2308 RVA: 0x0001CCCC File Offset: 0x0001AECC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetEntitlementCatalogItemResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000905 RID: 2309 RVA: 0x0001CD4C File Offset: 0x0001AF4C
	public override bool ParseFromResponseString(string response)
	{
		bool entitlementCatalogItemResponse_ParseFromResponseString = MothershipApiPINVOKE.GetEntitlementCatalogItemResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return entitlementCatalogItemResponse_ParseFromResponseString;
	}

	// Token: 0x06000906 RID: 2310 RVA: 0x0001CD68 File Offset: 0x0001AF68
	public static GetEntitlementCatalogItemResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr entitlementCatalogItemResponse_FromMothershipResponse = MothershipApiPINVOKE.GetEntitlementCatalogItemResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		GetEntitlementCatalogItemResponse result = (entitlementCatalogItemResponse_FromMothershipResponse == IntPtr.Zero) ? null : new GetEntitlementCatalogItemResponse(entitlementCatalogItemResponse_FromMothershipResponse, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000158 RID: 344
	// (get) Token: 0x06000908 RID: 2312 RVA: 0x0001CDC8 File Offset: 0x0001AFC8
	// (set) Token: 0x06000907 RID: 2311 RVA: 0x0001CDA5 File Offset: 0x0001AFA5
	public MothershipEntitlementCatalogItem result
	{
		get
		{
			IntPtr entitlementCatalogItemResponse_result_get = MothershipApiPINVOKE.GetEntitlementCatalogItemResponse_result_get(this.swigCPtr);
			MothershipEntitlementCatalogItem result = (entitlementCatalogItemResponse_result_get == IntPtr.Zero) ? null : new MothershipEntitlementCatalogItem(entitlementCatalogItemResponse_result_get, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GetEntitlementCatalogItemResponse_result_set(this.swigCPtr, MothershipEntitlementCatalogItem.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000909 RID: 2313 RVA: 0x0001CE05 File Offset: 0x0001B005
	public GetEntitlementCatalogItemResponse() : this(MothershipApiPINVOKE.new_GetEntitlementCatalogItemResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001CA RID: 458
	private HandleRef swigCPtr;
}
