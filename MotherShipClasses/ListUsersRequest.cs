using System;
using System.Runtime.InteropServices;

// Token: 0x0200016B RID: 363
public class ListUsersRequest : MothershipRequest
{
	// Token: 0x06001131 RID: 4401 RVA: 0x00035B08 File Offset: 0x00033D08
	internal ListUsersRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListUsersRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001132 RID: 4402 RVA: 0x00035B24 File Offset: 0x00033D24
	internal static HandleRef getCPtr(ListUsersRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001133 RID: 4403 RVA: 0x00035B3B File Offset: 0x00033D3B
	internal static HandleRef swigRelease(ListUsersRequest obj)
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

	// Token: 0x06001134 RID: 4404 RVA: 0x00035B74 File Offset: 0x00033D74
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListUsersRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06001135 RID: 4405 RVA: 0x00035BF4 File Offset: 0x00033DF4
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListUsersRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700025E RID: 606
	// (get) Token: 0x06001137 RID: 4407 RVA: 0x00035C2F File Offset: 0x00033E2F
	// (set) Token: 0x06001136 RID: 4406 RVA: 0x00035C14 File Offset: 0x00033E14
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListUsersRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListUsersRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700025F RID: 607
	// (get) Token: 0x06001139 RID: 4409 RVA: 0x00035C64 File Offset: 0x00033E64
	// (set) Token: 0x06001138 RID: 4408 RVA: 0x00035C49 File Offset: 0x00033E49
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListUsersRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListUsersRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000260 RID: 608
	// (get) Token: 0x0600113B RID: 4411 RVA: 0x00035C99 File Offset: 0x00033E99
	// (set) Token: 0x0600113A RID: 4410 RVA: 0x00035C7E File Offset: 0x00033E7E
	public string lastMotherhsipId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListUsersRequest_lastMotherhsipId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListUsersRequest_lastMotherhsipId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600113C RID: 4412 RVA: 0x00035CB3 File Offset: 0x00033EB3
	public ListUsersRequest() : this(MothershipApiPINVOKE.new_ListUsersRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000347 RID: 839
	private HandleRef swigCPtr;
}
