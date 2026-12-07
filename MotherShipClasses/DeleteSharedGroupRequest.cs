using System;
using System.Runtime.InteropServices;

// Token: 0x02000092 RID: 146
public class DeleteSharedGroupRequest : MothershipRequest
{
	// Token: 0x06000706 RID: 1798 RVA: 0x00016D53 File Offset: 0x00014F53
	internal DeleteSharedGroupRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteSharedGroupRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000707 RID: 1799 RVA: 0x00016D6F File Offset: 0x00014F6F
	internal static HandleRef getCPtr(DeleteSharedGroupRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000708 RID: 1800 RVA: 0x00016D86 File Offset: 0x00014F86
	internal static HandleRef swigRelease(DeleteSharedGroupRequest obj)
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

	// Token: 0x06000709 RID: 1801 RVA: 0x00016DC0 File Offset: 0x00014FC0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteSharedGroupRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000112 RID: 274
	// (get) Token: 0x0600070B RID: 1803 RVA: 0x00016E5B File Offset: 0x0001505B
	// (set) Token: 0x0600070A RID: 1802 RVA: 0x00016E40 File Offset: 0x00015040
	public string sharedGroupId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteSharedGroupRequest_sharedGroupId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteSharedGroupRequest_sharedGroupId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600070C RID: 1804 RVA: 0x00016E75 File Offset: 0x00015075
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.DeleteSharedGroupRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600070D RID: 1805 RVA: 0x00016E95 File Offset: 0x00015095
	public DeleteSharedGroupRequest() : this(MothershipApiPINVOKE.new_DeleteSharedGroupRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000162 RID: 354
	private HandleRef swigCPtr;
}
