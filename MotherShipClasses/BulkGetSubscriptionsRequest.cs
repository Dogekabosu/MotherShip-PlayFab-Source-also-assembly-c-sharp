using System;
using System.Runtime.InteropServices;

// Token: 0x02000025 RID: 37
public class BulkGetSubscriptionsRequest : MothershipRequest
{
	// Token: 0x06000220 RID: 544 RVA: 0x00007E54 File Offset: 0x00006054
	internal BulkGetSubscriptionsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.BulkGetSubscriptionsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00007E70 File Offset: 0x00006070
	internal static HandleRef getCPtr(BulkGetSubscriptionsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000222 RID: 546 RVA: 0x00007E87 File Offset: 0x00006087
	internal static HandleRef swigRelease(BulkGetSubscriptionsRequest obj)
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

	// Token: 0x06000223 RID: 547 RVA: 0x00007EC0 File Offset: 0x000060C0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_BulkGetSubscriptionsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000224 RID: 548 RVA: 0x00007F40 File Offset: 0x00006140
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.BulkGetSubscriptionsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700004A RID: 74
	// (get) Token: 0x06000226 RID: 550 RVA: 0x00007F80 File Offset: 0x00006180
	// (set) Token: 0x06000225 RID: 549 RVA: 0x00007F60 File Offset: 0x00006160
	public PlatformAndSkuVector PlatformSkus
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.BulkGetSubscriptionsRequest_PlatformSkus_get(this.swigCPtr);
			PlatformAndSkuVector result = (intPtr == IntPtr.Zero) ? null : new PlatformAndSkuVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.BulkGetSubscriptionsRequest_PlatformSkus_set(this.swigCPtr, PlatformAndSkuVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700004B RID: 75
	// (get) Token: 0x06000228 RID: 552 RVA: 0x00007FE0 File Offset: 0x000061E0
	// (set) Token: 0x06000227 RID: 551 RVA: 0x00007FBD File Offset: 0x000061BD
	public StringVector CatalogIds
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.BulkGetSubscriptionsRequest_CatalogIds_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.BulkGetSubscriptionsRequest_CatalogIds_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700004C RID: 76
	// (get) Token: 0x0600022A RID: 554 RVA: 0x00008040 File Offset: 0x00006240
	// (set) Token: 0x06000229 RID: 553 RVA: 0x0000801D File Offset: 0x0000621D
	public StringVector PlayerIds
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.BulkGetSubscriptionsRequest_PlayerIds_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.BulkGetSubscriptionsRequest_PlayerIds_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600022B RID: 555 RVA: 0x0000807D File Offset: 0x0000627D
	public BulkGetSubscriptionsRequest() : this(MothershipApiPINVOKE.new_BulkGetSubscriptionsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000055 RID: 85
	private HandleRef swigCPtr;
}
