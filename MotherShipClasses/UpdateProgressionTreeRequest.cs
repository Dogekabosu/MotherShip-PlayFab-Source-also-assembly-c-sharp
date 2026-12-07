using System;
using System.Runtime.InteropServices;

// Token: 0x020002A0 RID: 672
public class UpdateProgressionTreeRequest : MothershipRequest
{
	// Token: 0x06004112 RID: 16658 RVA: 0x0006A5BC File Offset: 0x000687BC
	internal UpdateProgressionTreeRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateProgressionTreeRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004113 RID: 16659 RVA: 0x0006A5D8 File Offset: 0x000687D8
	internal static HandleRef getCPtr(UpdateProgressionTreeRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004114 RID: 16660 RVA: 0x0006A5EF File Offset: 0x000687EF
	internal static HandleRef swigRelease(UpdateProgressionTreeRequest obj)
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

	// Token: 0x06004115 RID: 16661 RVA: 0x0006A628 File Offset: 0x00068828
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateProgressionTreeRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004116 RID: 16662 RVA: 0x0006A6A8 File Offset: 0x000688A8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateProgressionTreeRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005FB RID: 1531
	// (get) Token: 0x06004118 RID: 16664 RVA: 0x0006A6E3 File Offset: 0x000688E3
	// (set) Token: 0x06004117 RID: 16663 RVA: 0x0006A6C8 File Offset: 0x000688C8
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTreeRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTreeRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005FC RID: 1532
	// (get) Token: 0x0600411A RID: 16666 RVA: 0x0006A718 File Offset: 0x00068918
	// (set) Token: 0x06004119 RID: 16665 RVA: 0x0006A6FD File Offset: 0x000688FD
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTreeRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTreeRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005FD RID: 1533
	// (get) Token: 0x0600411C RID: 16668 RVA: 0x0006A74D File Offset: 0x0006894D
	// (set) Token: 0x0600411B RID: 16667 RVA: 0x0006A732 File Offset: 0x00068932
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTreeRequest_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTreeRequest_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005FE RID: 1534
	// (get) Token: 0x0600411E RID: 16670 RVA: 0x0006A782 File Offset: 0x00068982
	// (set) Token: 0x0600411D RID: 16669 RVA: 0x0006A767 File Offset: 0x00068967
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTreeRequest_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTreeRequest_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600411F RID: 16671 RVA: 0x0006A79C File Offset: 0x0006899C
	public UpdateProgressionTreeRequest() : this(MothershipApiPINVOKE.new_UpdateProgressionTreeRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005D1 RID: 1489
	private HandleRef swigCPtr;
}
