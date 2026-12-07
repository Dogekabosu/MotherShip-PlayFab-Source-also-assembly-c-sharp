using System;
using System.Runtime.InteropServices;

// Token: 0x02000280 RID: 640
public class UpdateEntitlementCatalogItemResponse : MothershipResponse
{
	// Token: 0x06003FB8 RID: 16312 RVA: 0x00066271 File Offset: 0x00064471
	internal UpdateEntitlementCatalogItemResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateEntitlementCatalogItemResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003FB9 RID: 16313 RVA: 0x0006628D File Offset: 0x0006448D
	internal static HandleRef getCPtr(UpdateEntitlementCatalogItemResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003FBA RID: 16314 RVA: 0x000662A4 File Offset: 0x000644A4
	internal static HandleRef swigRelease(UpdateEntitlementCatalogItemResponse obj)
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

	// Token: 0x06003FBB RID: 16315 RVA: 0x000662DC File Offset: 0x000644DC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateEntitlementCatalogItemResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003FBC RID: 16316 RVA: 0x0006635C File Offset: 0x0006455C
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.UpdateEntitlementCatalogItemResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003FBD RID: 16317 RVA: 0x00066378 File Offset: 0x00064578
	public static UpdateEntitlementCatalogItemResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UpdateEntitlementCatalogItemResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		UpdateEntitlementCatalogItemResponse result = (intPtr == IntPtr.Zero) ? null : new UpdateEntitlementCatalogItemResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005C4 RID: 1476
	// (get) Token: 0x06003FBF RID: 16319 RVA: 0x000663D8 File Offset: 0x000645D8
	// (set) Token: 0x06003FBE RID: 16318 RVA: 0x000663B5 File Offset: 0x000645B5
	public MothershipEntitlementCatalogItem result
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateEntitlementCatalogItemResponse_result_get(this.swigCPtr);
			MothershipEntitlementCatalogItem result = (intPtr == IntPtr.Zero) ? null : new MothershipEntitlementCatalogItem(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateEntitlementCatalogItemResponse_result_set(this.swigCPtr, MothershipEntitlementCatalogItem.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003FC0 RID: 16320 RVA: 0x00066415 File Offset: 0x00064615
	public UpdateEntitlementCatalogItemResponse() : this(MothershipApiPINVOKE.new_UpdateEntitlementCatalogItemResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000590 RID: 1424
	private HandleRef swigCPtr;
}
