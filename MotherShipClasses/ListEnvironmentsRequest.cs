using System;
using System.Runtime.InteropServices;

// Token: 0x02000130 RID: 304
public class ListEnvironmentsRequest : MothershipRequest
{
	// Token: 0x06000E65 RID: 3685 RVA: 0x0002D1DF File Offset: 0x0002B3DF
	internal ListEnvironmentsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListEnvironmentsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000E66 RID: 3686 RVA: 0x0002D1FB File Offset: 0x0002B3FB
	internal static HandleRef getCPtr(ListEnvironmentsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000E67 RID: 3687 RVA: 0x0002D212 File Offset: 0x0002B412
	internal static HandleRef swigRelease(ListEnvironmentsRequest obj)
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

	// Token: 0x06000E68 RID: 3688 RVA: 0x0002D24C File Offset: 0x0002B44C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListEnvironmentsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000E69 RID: 3689 RVA: 0x0002D2CC File Offset: 0x0002B4CC
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListEnvironmentsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000201 RID: 513
	// (get) Token: 0x06000E6B RID: 3691 RVA: 0x0002D307 File Offset: 0x0002B507
	// (set) Token: 0x06000E6A RID: 3690 RVA: 0x0002D2EC File Offset: 0x0002B4EC
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListEnvironmentsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListEnvironmentsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000E6C RID: 3692 RVA: 0x0002D321 File Offset: 0x0002B521
	public ListEnvironmentsRequest() : this(MothershipApiPINVOKE.new_ListEnvironmentsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002C5 RID: 709
	private HandleRef swigCPtr;
}
