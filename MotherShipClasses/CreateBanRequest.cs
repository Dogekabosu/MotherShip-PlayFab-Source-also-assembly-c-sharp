using System;
using System.Runtime.InteropServices;

// Token: 0x0200003B RID: 59
public class CreateBanRequest : MothershipRequest
{
	// Token: 0x0600032B RID: 811 RVA: 0x0000B298 File Offset: 0x00009498
	internal CreateBanRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateBanRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600032C RID: 812 RVA: 0x0000B2B4 File Offset: 0x000094B4
	internal static HandleRef getCPtr(CreateBanRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600032D RID: 813 RVA: 0x0000B2CB File Offset: 0x000094CB
	internal static HandleRef swigRelease(CreateBanRequest obj)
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

	// Token: 0x0600032E RID: 814 RVA: 0x0000B304 File Offset: 0x00009504
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateBanRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600032F RID: 815 RVA: 0x0000B384 File Offset: 0x00009584
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateBanRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000069 RID: 105
	// (get) Token: 0x06000331 RID: 817 RVA: 0x0000B3BF File Offset: 0x000095BF
	// (set) Token: 0x06000330 RID: 816 RVA: 0x0000B3A4 File Offset: 0x000095A4
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateBanRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateBanRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700006A RID: 106
	// (get) Token: 0x06000333 RID: 819 RVA: 0x0000B3F4 File Offset: 0x000095F4
	// (set) Token: 0x06000332 RID: 818 RVA: 0x0000B3D9 File Offset: 0x000095D9
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateBanRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateBanRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700006B RID: 107
	// (get) Token: 0x06000335 RID: 821 RVA: 0x0000B429 File Offset: 0x00009629
	// (set) Token: 0x06000334 RID: 820 RVA: 0x0000B40E File Offset: 0x0000960E
	public string player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateBanRequest_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateBanRequest_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700006C RID: 108
	// (get) Token: 0x06000337 RID: 823 RVA: 0x0000B45E File Offset: 0x0000965E
	// (set) Token: 0x06000336 RID: 822 RVA: 0x0000B443 File Offset: 0x00009643
	public int category
	{
		get
		{
			int result = MothershipApiPINVOKE.CreateBanRequest_category_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateBanRequest_category_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700006D RID: 109
	// (get) Token: 0x06000339 RID: 825 RVA: 0x0000B493 File Offset: 0x00009693
	// (set) Token: 0x06000338 RID: 824 RVA: 0x0000B478 File Offset: 0x00009678
	public string reason
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateBanRequest_reason_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateBanRequest_reason_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700006E RID: 110
	// (get) Token: 0x0600033B RID: 827 RVA: 0x0000B4C8 File Offset: 0x000096C8
	// (set) Token: 0x0600033A RID: 826 RVA: 0x0000B4AD File Offset: 0x000096AD
	public int duration_minutes
	{
		get
		{
			int result = MothershipApiPINVOKE.CreateBanRequest_duration_minutes_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateBanRequest_duration_minutes_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700006F RID: 111
	// (get) Token: 0x0600033D RID: 829 RVA: 0x0000B4FD File Offset: 0x000096FD
	// (set) Token: 0x0600033C RID: 828 RVA: 0x0000B4E2 File Offset: 0x000096E2
	public bool org_wide
	{
		get
		{
			bool result = MothershipApiPINVOKE.CreateBanRequest_org_wide_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateBanRequest_org_wide_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000070 RID: 112
	// (get) Token: 0x0600033F RID: 831 RVA: 0x0000B532 File Offset: 0x00009732
	// (set) Token: 0x0600033E RID: 830 RVA: 0x0000B517 File Offset: 0x00009717
	public string metadata
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateBanRequest_metadata_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateBanRequest_metadata_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000340 RID: 832 RVA: 0x0000B54C File Offset: 0x0000974C
	public CreateBanRequest() : this(MothershipApiPINVOKE.new_CreateBanRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400008B RID: 139
	private HandleRef swigCPtr;
}
