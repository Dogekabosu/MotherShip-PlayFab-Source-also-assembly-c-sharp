using System;
using System.Runtime.InteropServices;

// Token: 0x0200020C RID: 524
public class RevokeBanRequest : MothershipRequest
{
	// Token: 0x06003933 RID: 14643 RVA: 0x00054B38 File Offset: 0x00052D38
	internal RevokeBanRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RevokeBanRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003934 RID: 14644 RVA: 0x00054B54 File Offset: 0x00052D54
	internal static HandleRef getCPtr(RevokeBanRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003935 RID: 14645 RVA: 0x00054B6B File Offset: 0x00052D6B
	internal static HandleRef swigRelease(RevokeBanRequest obj)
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

	// Token: 0x06003936 RID: 14646 RVA: 0x00054BA4 File Offset: 0x00052DA4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RevokeBanRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003937 RID: 14647 RVA: 0x00054C24 File Offset: 0x00052E24
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.RevokeBanRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170004C5 RID: 1221
	// (get) Token: 0x06003939 RID: 14649 RVA: 0x00054C5F File Offset: 0x00052E5F
	// (set) Token: 0x06003938 RID: 14648 RVA: 0x00054C44 File Offset: 0x00052E44
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.RevokeBanRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RevokeBanRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004C6 RID: 1222
	// (get) Token: 0x0600393B RID: 14651 RVA: 0x00054C94 File Offset: 0x00052E94
	// (set) Token: 0x0600393A RID: 14650 RVA: 0x00054C79 File Offset: 0x00052E79
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.RevokeBanRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RevokeBanRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004C7 RID: 1223
	// (get) Token: 0x0600393D RID: 14653 RVA: 0x00054CC9 File Offset: 0x00052EC9
	// (set) Token: 0x0600393C RID: 14652 RVA: 0x00054CAE File Offset: 0x00052EAE
	public string ban_id
	{
		get
		{
			string result = MothershipApiPINVOKE.RevokeBanRequest_ban_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RevokeBanRequest_ban_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600393E RID: 14654 RVA: 0x00054CE3 File Offset: 0x00052EE3
	public RevokeBanRequest() : this(MothershipApiPINVOKE.new_RevokeBanRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004B6 RID: 1206
	private HandleRef swigCPtr;
}
