using System;
using System.Runtime.InteropServices;

// Token: 0x0200015A RID: 346
public class ListTitlesRequest : MothershipRequest
{
	// Token: 0x06001046 RID: 4166 RVA: 0x00032ECB File Offset: 0x000310CB
	internal ListTitlesRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListTitlesRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001047 RID: 4167 RVA: 0x00032EE7 File Offset: 0x000310E7
	internal static HandleRef getCPtr(ListTitlesRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001048 RID: 4168 RVA: 0x00032EFE File Offset: 0x000310FE
	internal static HandleRef swigRelease(ListTitlesRequest obj)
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

	// Token: 0x06001049 RID: 4169 RVA: 0x00032F38 File Offset: 0x00031138
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListTitlesRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600104A RID: 4170 RVA: 0x00032FB8 File Offset: 0x000311B8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListTitlesRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600104B RID: 4171 RVA: 0x00032FD8 File Offset: 0x000311D8
	public ListTitlesRequest() : this(MothershipApiPINVOKE.new_ListTitlesRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000322 RID: 802
	private HandleRef swigCPtr;
}
