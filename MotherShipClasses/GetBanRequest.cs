using System;
using System.Runtime.InteropServices;

// Token: 0x020000B8 RID: 184
public class GetBanRequest : MothershipRequest
{
	// Token: 0x060008B4 RID: 2228 RVA: 0x0001BDBC File Offset: 0x00019FBC
	internal GetBanRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetBanRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060008B5 RID: 2229 RVA: 0x0001BDD8 File Offset: 0x00019FD8
	internal static HandleRef getCPtr(GetBanRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060008B6 RID: 2230 RVA: 0x0001BDEF File Offset: 0x00019FEF
	internal static HandleRef swigRelease(GetBanRequest obj)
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

	// Token: 0x060008B7 RID: 2231 RVA: 0x0001BE28 File Offset: 0x0001A028
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetBanRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060008B8 RID: 2232 RVA: 0x0001BEA8 File Offset: 0x0001A0A8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.GetBanRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700014E RID: 334
	// (get) Token: 0x060008BA RID: 2234 RVA: 0x0001BEE3 File Offset: 0x0001A0E3
	// (set) Token: 0x060008B9 RID: 2233 RVA: 0x0001BEC8 File Offset: 0x0001A0C8
	public string title_id
	{
		get
		{
			string banRequest_title_id_get = MothershipApiPINVOKE.GetBanRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return banRequest_title_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetBanRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700014F RID: 335
	// (get) Token: 0x060008BC RID: 2236 RVA: 0x0001BF18 File Offset: 0x0001A118
	// (set) Token: 0x060008BB RID: 2235 RVA: 0x0001BEFD File Offset: 0x0001A0FD
	public string env_id
	{
		get
		{
			string banRequest_env_id_get = MothershipApiPINVOKE.GetBanRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return banRequest_env_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetBanRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000150 RID: 336
	// (get) Token: 0x060008BE RID: 2238 RVA: 0x0001BF4D File Offset: 0x0001A14D
	// (set) Token: 0x060008BD RID: 2237 RVA: 0x0001BF32 File Offset: 0x0001A132
	public string ban_id
	{
		get
		{
			string banRequest_ban_id_get = MothershipApiPINVOKE.GetBanRequest_ban_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return banRequest_ban_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetBanRequest_ban_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060008BF RID: 2239 RVA: 0x0001BF67 File Offset: 0x0001A167
	public GetBanRequest() : this(MothershipApiPINVOKE.new_GetBanRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001BC RID: 444
	private HandleRef swigCPtr;
}
