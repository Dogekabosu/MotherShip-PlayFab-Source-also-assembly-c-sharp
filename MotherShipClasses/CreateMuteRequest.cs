using System;
using System.Runtime.InteropServices;

// Token: 0x02000049 RID: 73
public class CreateMuteRequest : MothershipRequest
{
	// Token: 0x060003BF RID: 959 RVA: 0x0000CE80 File Offset: 0x0000B080
	internal CreateMuteRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateMuteRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060003C0 RID: 960 RVA: 0x0000CE9C File Offset: 0x0000B09C
	internal static HandleRef getCPtr(CreateMuteRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060003C1 RID: 961 RVA: 0x0000CEB3 File Offset: 0x0000B0B3
	internal static HandleRef swigRelease(CreateMuteRequest obj)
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

	// Token: 0x060003C2 RID: 962 RVA: 0x0000CEEC File Offset: 0x0000B0EC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateMuteRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060003C3 RID: 963 RVA: 0x0000CF6C File Offset: 0x0000B16C
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateMuteRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000080 RID: 128
	// (get) Token: 0x060003C5 RID: 965 RVA: 0x0000CFA7 File Offset: 0x0000B1A7
	// (set) Token: 0x060003C4 RID: 964 RVA: 0x0000CF8C File Offset: 0x0000B18C
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateMuteRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateMuteRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000081 RID: 129
	// (get) Token: 0x060003C7 RID: 967 RVA: 0x0000CFDC File Offset: 0x0000B1DC
	// (set) Token: 0x060003C6 RID: 966 RVA: 0x0000CFC1 File Offset: 0x0000B1C1
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateMuteRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateMuteRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000082 RID: 130
	// (get) Token: 0x060003C9 RID: 969 RVA: 0x0000D011 File Offset: 0x0000B211
	// (set) Token: 0x060003C8 RID: 968 RVA: 0x0000CFF6 File Offset: 0x0000B1F6
	public string player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateMuteRequest_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateMuteRequest_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000083 RID: 131
	// (get) Token: 0x060003CB RID: 971 RVA: 0x0000D046 File Offset: 0x0000B246
	// (set) Token: 0x060003CA RID: 970 RVA: 0x0000D02B File Offset: 0x0000B22B
	public int duration_minutes
	{
		get
		{
			int result = MothershipApiPINVOKE.CreateMuteRequest_duration_minutes_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateMuteRequest_duration_minutes_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000084 RID: 132
	// (get) Token: 0x060003CD RID: 973 RVA: 0x0000D07B File Offset: 0x0000B27B
	// (set) Token: 0x060003CC RID: 972 RVA: 0x0000D060 File Offset: 0x0000B260
	public string source
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateMuteRequest_source_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateMuteRequest_source_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000085 RID: 133
	// (get) Token: 0x060003CF RID: 975 RVA: 0x0000D0B0 File Offset: 0x0000B2B0
	// (set) Token: 0x060003CE RID: 974 RVA: 0x0000D095 File Offset: 0x0000B295
	public string reason
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateMuteRequest_reason_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateMuteRequest_reason_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060003D0 RID: 976 RVA: 0x0000D0CA File Offset: 0x0000B2CA
	public CreateMuteRequest() : this(MothershipApiPINVOKE.new_CreateMuteRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040000A5 RID: 165
	private HandleRef swigCPtr;
}
