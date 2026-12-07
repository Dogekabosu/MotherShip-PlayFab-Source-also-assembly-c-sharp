using System;
using System.Runtime.InteropServices;

// Token: 0x020000F2 RID: 242
public class GetTitleRequest : MothershipRequest
{
	// Token: 0x06000ADE RID: 2782 RVA: 0x000231FB File Offset: 0x000213FB
	internal GetTitleRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetTitleRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000ADF RID: 2783 RVA: 0x00023217 File Offset: 0x00021417
	internal static HandleRef getCPtr(GetTitleRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000AE0 RID: 2784 RVA: 0x0002322E File Offset: 0x0002142E
	internal static HandleRef swigRelease(GetTitleRequest obj)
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

	// Token: 0x06000AE1 RID: 2785 RVA: 0x00023268 File Offset: 0x00021468
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetTitleRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000AE2 RID: 2786 RVA: 0x000232E8 File Offset: 0x000214E8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.GetTitleRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000185 RID: 389
	// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x00023323 File Offset: 0x00021523
	// (set) Token: 0x06000AE3 RID: 2787 RVA: 0x00023308 File Offset: 0x00021508
	public string titleId
	{
		get
		{
			string titleRequest_titleId_get = MothershipApiPINVOKE.GetTitleRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return titleRequest_titleId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetTitleRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000AE5 RID: 2789 RVA: 0x0002333D File Offset: 0x0002153D
	public GetTitleRequest() : this(MothershipApiPINVOKE.new_GetTitleRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000241 RID: 577
	private HandleRef swigCPtr;
}
