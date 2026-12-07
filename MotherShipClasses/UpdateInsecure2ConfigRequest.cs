using System;
using System.Runtime.InteropServices;

// Token: 0x02000292 RID: 658
public class UpdateInsecure2ConfigRequest : MothershipRequest
{
	// Token: 0x06004070 RID: 16496 RVA: 0x00068653 File Offset: 0x00066853
	internal UpdateInsecure2ConfigRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateInsecure2ConfigRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004071 RID: 16497 RVA: 0x0006866F File Offset: 0x0006686F
	internal static HandleRef getCPtr(UpdateInsecure2ConfigRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004072 RID: 16498 RVA: 0x00068686 File Offset: 0x00066886
	internal static HandleRef swigRelease(UpdateInsecure2ConfigRequest obj)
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

	// Token: 0x06004073 RID: 16499 RVA: 0x000686C0 File Offset: 0x000668C0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateInsecure2ConfigRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004074 RID: 16500 RVA: 0x00068740 File Offset: 0x00066940
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateInsecure2ConfigRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005DE RID: 1502
	// (get) Token: 0x06004076 RID: 16502 RVA: 0x0006877B File Offset: 0x0006697B
	// (set) Token: 0x06004075 RID: 16501 RVA: 0x00068760 File Offset: 0x00066960
	public bool enabled
	{
		get
		{
			bool result = MothershipApiPINVOKE.UpdateInsecure2ConfigRequest_enabled_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateInsecure2ConfigRequest_enabled_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005DF RID: 1503
	// (get) Token: 0x06004078 RID: 16504 RVA: 0x000687B0 File Offset: 0x000669B0
	// (set) Token: 0x06004077 RID: 16503 RVA: 0x00068795 File Offset: 0x00066995
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateInsecure2ConfigRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateInsecure2ConfigRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005E0 RID: 1504
	// (get) Token: 0x0600407A RID: 16506 RVA: 0x000687E5 File Offset: 0x000669E5
	// (set) Token: 0x06004079 RID: 16505 RVA: 0x000687CA File Offset: 0x000669CA
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateInsecure2ConfigRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateInsecure2ConfigRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600407B RID: 16507 RVA: 0x000687FF File Offset: 0x000669FF
	public UpdateInsecure2ConfigRequest() : this(MothershipApiPINVOKE.new_UpdateInsecure2ConfigRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005B1 RID: 1457
	private HandleRef swigCPtr;
}
