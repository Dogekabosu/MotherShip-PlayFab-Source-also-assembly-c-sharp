using System;
using System.Runtime.InteropServices;

// Token: 0x0200001F RID: 31
public class BulkGetAccountLinksRequest : MothershipRequest
{
	// Token: 0x060001EE RID: 494 RVA: 0x000073FF File Offset: 0x000055FF
	internal BulkGetAccountLinksRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.BulkGetAccountLinksRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060001EF RID: 495 RVA: 0x0000741B File Offset: 0x0000561B
	internal static HandleRef getCPtr(BulkGetAccountLinksRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x00007432 File Offset: 0x00005632
	internal static HandleRef swigRelease(BulkGetAccountLinksRequest obj)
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

	// Token: 0x060001F1 RID: 497 RVA: 0x0000746C File Offset: 0x0000566C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_BulkGetAccountLinksRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000046 RID: 70
	// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000750C File Offset: 0x0000570C
	// (set) Token: 0x060001F2 RID: 498 RVA: 0x000074EC File Offset: 0x000056EC
	public AccountLinkLookupVector Lookups
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.BulkGetAccountLinksRequest_Lookups_get(this.swigCPtr);
			AccountLinkLookupVector result = (intPtr == IntPtr.Zero) ? null : new AccountLinkLookupVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.BulkGetAccountLinksRequest_Lookups_set(this.swigCPtr, AccountLinkLookupVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x00007549 File Offset: 0x00005749
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.BulkGetAccountLinksRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x00007569 File Offset: 0x00005769
	public BulkGetAccountLinksRequest() : this(MothershipApiPINVOKE.new_BulkGetAccountLinksRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400004C RID: 76
	private HandleRef swigCPtr;
}
