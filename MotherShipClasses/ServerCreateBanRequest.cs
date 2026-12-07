using System;
using System.Runtime.InteropServices;

// Token: 0x0200021C RID: 540
public class ServerCreateBanRequest : MothershipRequest
{
	// Token: 0x060039CF RID: 14799 RVA: 0x00056AEF File Offset: 0x00054CEF
	internal ServerCreateBanRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerCreateBanRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060039D0 RID: 14800 RVA: 0x00056B0B File Offset: 0x00054D0B
	internal static HandleRef getCPtr(ServerCreateBanRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060039D1 RID: 14801 RVA: 0x00056B22 File Offset: 0x00054D22
	internal static HandleRef swigRelease(ServerCreateBanRequest obj)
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

	// Token: 0x060039D2 RID: 14802 RVA: 0x00056B5C File Offset: 0x00054D5C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerCreateBanRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060039D3 RID: 14803 RVA: 0x00056BDC File Offset: 0x00054DDC
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ServerCreateBanRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170004D7 RID: 1239
	// (get) Token: 0x060039D5 RID: 14805 RVA: 0x00056C17 File Offset: 0x00054E17
	// (set) Token: 0x060039D4 RID: 14804 RVA: 0x00056BFC File Offset: 0x00054DFC
	public string player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ServerCreateBanRequest_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerCreateBanRequest_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004D8 RID: 1240
	// (get) Token: 0x060039D7 RID: 14807 RVA: 0x00056C4C File Offset: 0x00054E4C
	// (set) Token: 0x060039D6 RID: 14806 RVA: 0x00056C31 File Offset: 0x00054E31
	public bool org_wide
	{
		get
		{
			bool result = MothershipApiPINVOKE.ServerCreateBanRequest_org_wide_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerCreateBanRequest_org_wide_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004D9 RID: 1241
	// (get) Token: 0x060039D9 RID: 14809 RVA: 0x00056C81 File Offset: 0x00054E81
	// (set) Token: 0x060039D8 RID: 14808 RVA: 0x00056C66 File Offset: 0x00054E66
	public int category
	{
		get
		{
			int result = MothershipApiPINVOKE.ServerCreateBanRequest_category_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerCreateBanRequest_category_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004DA RID: 1242
	// (get) Token: 0x060039DB RID: 14811 RVA: 0x00056CB6 File Offset: 0x00054EB6
	// (set) Token: 0x060039DA RID: 14810 RVA: 0x00056C9B File Offset: 0x00054E9B
	public string reason
	{
		get
		{
			string result = MothershipApiPINVOKE.ServerCreateBanRequest_reason_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerCreateBanRequest_reason_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004DB RID: 1243
	// (get) Token: 0x060039DD RID: 14813 RVA: 0x00056CEB File Offset: 0x00054EEB
	// (set) Token: 0x060039DC RID: 14812 RVA: 0x00056CD0 File Offset: 0x00054ED0
	public int duration_minutes
	{
		get
		{
			int result = MothershipApiPINVOKE.ServerCreateBanRequest_duration_minutes_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerCreateBanRequest_duration_minutes_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004DC RID: 1244
	// (get) Token: 0x060039DF RID: 14815 RVA: 0x00056D20 File Offset: 0x00054F20
	// (set) Token: 0x060039DE RID: 14814 RVA: 0x00056D05 File Offset: 0x00054F05
	public string metadata
	{
		get
		{
			string result = MothershipApiPINVOKE.ServerCreateBanRequest_metadata_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerCreateBanRequest_metadata_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004DD RID: 1245
	// (get) Token: 0x060039E1 RID: 14817 RVA: 0x00056D55 File Offset: 0x00054F55
	// (set) Token: 0x060039E0 RID: 14816 RVA: 0x00056D3A File Offset: 0x00054F3A
	public string source
	{
		get
		{
			string result = MothershipApiPINVOKE.ServerCreateBanRequest_source_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerCreateBanRequest_source_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004DE RID: 1246
	// (get) Token: 0x060039E3 RID: 14819 RVA: 0x00056D8A File Offset: 0x00054F8A
	// (set) Token: 0x060039E2 RID: 14818 RVA: 0x00056D6F File Offset: 0x00054F6F
	public bool is_hardware_ban
	{
		get
		{
			bool result = MothershipApiPINVOKE.ServerCreateBanRequest_is_hardware_ban_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerCreateBanRequest_is_hardware_ban_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060039E4 RID: 14820 RVA: 0x00056DA4 File Offset: 0x00054FA4
	public ServerCreateBanRequest() : this(MothershipApiPINVOKE.new_ServerCreateBanRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004D9 RID: 1241
	private HandleRef swigCPtr;
}
