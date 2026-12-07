using System;
using System.Runtime.InteropServices;

// Token: 0x0200020E RID: 526
public class RevokeMuteRequest : MothershipRequest
{
	// Token: 0x06003948 RID: 14664 RVA: 0x00054F80 File Offset: 0x00053180
	internal RevokeMuteRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RevokeMuteRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003949 RID: 14665 RVA: 0x00054F9C File Offset: 0x0005319C
	internal static HandleRef getCPtr(RevokeMuteRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600394A RID: 14666 RVA: 0x00054FB3 File Offset: 0x000531B3
	internal static HandleRef swigRelease(RevokeMuteRequest obj)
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

	// Token: 0x0600394B RID: 14667 RVA: 0x00054FEC File Offset: 0x000531EC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RevokeMuteRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600394C RID: 14668 RVA: 0x0005506C File Offset: 0x0005326C
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.RevokeMuteRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170004C8 RID: 1224
	// (get) Token: 0x0600394E RID: 14670 RVA: 0x000550A7 File Offset: 0x000532A7
	// (set) Token: 0x0600394D RID: 14669 RVA: 0x0005508C File Offset: 0x0005328C
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.RevokeMuteRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RevokeMuteRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004C9 RID: 1225
	// (get) Token: 0x06003950 RID: 14672 RVA: 0x000550DC File Offset: 0x000532DC
	// (set) Token: 0x0600394F RID: 14671 RVA: 0x000550C1 File Offset: 0x000532C1
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.RevokeMuteRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RevokeMuteRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004CA RID: 1226
	// (get) Token: 0x06003952 RID: 14674 RVA: 0x00055111 File Offset: 0x00053311
	// (set) Token: 0x06003951 RID: 14673 RVA: 0x000550F6 File Offset: 0x000532F6
	public string player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.RevokeMuteRequest_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RevokeMuteRequest_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004CB RID: 1227
	// (get) Token: 0x06003954 RID: 14676 RVA: 0x00055146 File Offset: 0x00053346
	// (set) Token: 0x06003953 RID: 14675 RVA: 0x0005512B File Offset: 0x0005332B
	public string mute_id
	{
		get
		{
			string result = MothershipApiPINVOKE.RevokeMuteRequest_mute_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RevokeMuteRequest_mute_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003955 RID: 14677 RVA: 0x00055160 File Offset: 0x00053360
	public RevokeMuteRequest() : this(MothershipApiPINVOKE.new_RevokeMuteRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004BB RID: 1211
	private HandleRef swigCPtr;
}
