using System;
using System.Runtime.InteropServices;

// Token: 0x0200008C RID: 140
public class DeleteProgressionTreeRequest : MothershipRequest
{
	// Token: 0x060006CC RID: 1740 RVA: 0x000161BF File Offset: 0x000143BF
	internal DeleteProgressionTreeRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteProgressionTreeRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060006CD RID: 1741 RVA: 0x000161DB File Offset: 0x000143DB
	internal static HandleRef getCPtr(DeleteProgressionTreeRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060006CE RID: 1742 RVA: 0x000161F2 File Offset: 0x000143F2
	internal static HandleRef swigRelease(DeleteProgressionTreeRequest obj)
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

	// Token: 0x060006CF RID: 1743 RVA: 0x0001622C File Offset: 0x0001442C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteProgressionTreeRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060006D0 RID: 1744 RVA: 0x000162AC File Offset: 0x000144AC
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.DeleteProgressionTreeRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700010B RID: 267
	// (get) Token: 0x060006D2 RID: 1746 RVA: 0x000162E7 File Offset: 0x000144E7
	// (set) Token: 0x060006D1 RID: 1745 RVA: 0x000162CC File Offset: 0x000144CC
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteProgressionTreeRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteProgressionTreeRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700010C RID: 268
	// (get) Token: 0x060006D4 RID: 1748 RVA: 0x0001631C File Offset: 0x0001451C
	// (set) Token: 0x060006D3 RID: 1747 RVA: 0x00016301 File Offset: 0x00014501
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteProgressionTreeRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteProgressionTreeRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700010D RID: 269
	// (get) Token: 0x060006D6 RID: 1750 RVA: 0x00016351 File Offset: 0x00014551
	// (set) Token: 0x060006D5 RID: 1749 RVA: 0x00016336 File Offset: 0x00014536
	public string treeId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteProgressionTreeRequest_treeId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteProgressionTreeRequest_treeId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060006D7 RID: 1751 RVA: 0x0001636B File Offset: 0x0001456B
	public DeleteProgressionTreeRequest() : this(MothershipApiPINVOKE.new_DeleteProgressionTreeRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000156 RID: 342
	private HandleRef swigCPtr;
}
