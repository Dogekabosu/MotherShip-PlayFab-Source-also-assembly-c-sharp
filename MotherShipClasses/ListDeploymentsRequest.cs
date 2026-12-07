using System;
using System.Runtime.InteropServices;

// Token: 0x02000126 RID: 294
public class ListDeploymentsRequest : MothershipRequest
{
	// Token: 0x06000DBB RID: 3515 RVA: 0x0002B4D7 File Offset: 0x000296D7
	internal ListDeploymentsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListDeploymentsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000DBC RID: 3516 RVA: 0x0002B4F3 File Offset: 0x000296F3
	internal static HandleRef getCPtr(ListDeploymentsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000DBD RID: 3517 RVA: 0x0002B50A File Offset: 0x0002970A
	internal static HandleRef swigRelease(ListDeploymentsRequest obj)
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

	// Token: 0x06000DBE RID: 3518 RVA: 0x0002B544 File Offset: 0x00029744
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListDeploymentsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000DBF RID: 3519 RVA: 0x0002B5C4 File Offset: 0x000297C4
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListDeploymentsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170001ED RID: 493
	// (get) Token: 0x06000DC1 RID: 3521 RVA: 0x0002B5FF File Offset: 0x000297FF
	// (set) Token: 0x06000DC0 RID: 3520 RVA: 0x0002B5E4 File Offset: 0x000297E4
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListDeploymentsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListDeploymentsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001EE RID: 494
	// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x0002B634 File Offset: 0x00029834
	// (set) Token: 0x06000DC2 RID: 3522 RVA: 0x0002B619 File Offset: 0x00029819
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListDeploymentsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListDeploymentsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000DC4 RID: 3524 RVA: 0x0002B64E File Offset: 0x0002984E
	public ListDeploymentsRequest() : this(MothershipApiPINVOKE.new_ListDeploymentsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002B3 RID: 691
	private HandleRef swigCPtr;
}
