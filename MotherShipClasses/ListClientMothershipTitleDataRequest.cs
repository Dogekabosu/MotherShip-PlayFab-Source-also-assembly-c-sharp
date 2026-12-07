using System;
using System.Runtime.InteropServices;

// Token: 0x02000122 RID: 290
public class ListClientMothershipTitleDataRequest : MothershipRequest
{
	// Token: 0x06000D9A RID: 3482 RVA: 0x0002ADCC File Offset: 0x00028FCC
	internal ListClientMothershipTitleDataRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListClientMothershipTitleDataRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000D9B RID: 3483 RVA: 0x0002ADE8 File Offset: 0x00028FE8
	internal static HandleRef getCPtr(ListClientMothershipTitleDataRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000D9C RID: 3484 RVA: 0x0002ADFF File Offset: 0x00028FFF
	internal static HandleRef swigRelease(ListClientMothershipTitleDataRequest obj)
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

	// Token: 0x06000D9D RID: 3485 RVA: 0x0002AE38 File Offset: 0x00029038
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListClientMothershipTitleDataRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000D9E RID: 3486 RVA: 0x0002AEB8 File Offset: 0x000290B8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListClientMothershipTitleDataRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170001EB RID: 491
	// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x0002AEF8 File Offset: 0x000290F8
	// (set) Token: 0x06000D9F RID: 3487 RVA: 0x0002AED8 File Offset: 0x000290D8
	public StringVector keys
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListClientMothershipTitleDataRequest_keys_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListClientMothershipTitleDataRequest_keys_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000DA1 RID: 3489 RVA: 0x0002AF35 File Offset: 0x00029135
	public ListClientMothershipTitleDataRequest() : this(MothershipApiPINVOKE.new_ListClientMothershipTitleDataRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002AC RID: 684
	private HandleRef swigCPtr;
}
