using System;
using System.Runtime.InteropServices;

// Token: 0x020001A7 RID: 423
public class MothershipMuteData : MothershipResponse
{
	// Token: 0x06003116 RID: 12566 RVA: 0x00040CF6 File Offset: 0x0003EEF6
	internal MothershipMuteData(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipMuteData_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003117 RID: 12567 RVA: 0x00040D12 File Offset: 0x0003EF12
	internal static HandleRef getCPtr(MothershipMuteData obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003118 RID: 12568 RVA: 0x00040D29 File Offset: 0x0003EF29
	internal static HandleRef swigRelease(MothershipMuteData obj)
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

	// Token: 0x06003119 RID: 12569 RVA: 0x00040D60 File Offset: 0x0003EF60
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipMuteData(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000336 RID: 822
	// (get) Token: 0x0600311B RID: 12571 RVA: 0x00040DFB File Offset: 0x0003EFFB
	// (set) Token: 0x0600311A RID: 12570 RVA: 0x00040DE0 File Offset: 0x0003EFE0
	public string mute_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipMuteData_mute_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipMuteData_mute_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000337 RID: 823
	// (get) Token: 0x0600311D RID: 12573 RVA: 0x00040E30 File Offset: 0x0003F030
	// (set) Token: 0x0600311C RID: 12572 RVA: 0x00040E15 File Offset: 0x0003F015
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipMuteData_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipMuteData_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000338 RID: 824
	// (get) Token: 0x0600311F RID: 12575 RVA: 0x00040E65 File Offset: 0x0003F065
	// (set) Token: 0x0600311E RID: 12574 RVA: 0x00040E4A File Offset: 0x0003F04A
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipMuteData_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipMuteData_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000339 RID: 825
	// (get) Token: 0x06003121 RID: 12577 RVA: 0x00040E9A File Offset: 0x0003F09A
	// (set) Token: 0x06003120 RID: 12576 RVA: 0x00040E7F File Offset: 0x0003F07F
	public string muted_user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipMuteData_muted_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipMuteData_muted_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700033A RID: 826
	// (get) Token: 0x06003123 RID: 12579 RVA: 0x00040ECF File Offset: 0x0003F0CF
	// (set) Token: 0x06003122 RID: 12578 RVA: 0x00040EB4 File Offset: 0x0003F0B4
	public string created_by
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipMuteData_created_by_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipMuteData_created_by_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700033B RID: 827
	// (get) Token: 0x06003125 RID: 12581 RVA: 0x00040F04 File Offset: 0x0003F104
	// (set) Token: 0x06003124 RID: 12580 RVA: 0x00040EE9 File Offset: 0x0003F0E9
	public string created_at
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipMuteData_created_at_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipMuteData_created_at_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700033C RID: 828
	// (get) Token: 0x06003127 RID: 12583 RVA: 0x00040F39 File Offset: 0x0003F139
	// (set) Token: 0x06003126 RID: 12582 RVA: 0x00040F1E File Offset: 0x0003F11E
	public string expires_at
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipMuteData_expires_at_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipMuteData_expires_at_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700033D RID: 829
	// (get) Token: 0x06003129 RID: 12585 RVA: 0x00040F6E File Offset: 0x0003F16E
	// (set) Token: 0x06003128 RID: 12584 RVA: 0x00040F53 File Offset: 0x0003F153
	public string reason
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipMuteData_reason_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipMuteData_reason_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700033E RID: 830
	// (get) Token: 0x0600312B RID: 12587 RVA: 0x00040FA3 File Offset: 0x0003F1A3
	// (set) Token: 0x0600312A RID: 12586 RVA: 0x00040F88 File Offset: 0x0003F188
	public int duration_minutes
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipMuteData_duration_minutes_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipMuteData_duration_minutes_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700033F RID: 831
	// (get) Token: 0x0600312D RID: 12589 RVA: 0x00040FD8 File Offset: 0x0003F1D8
	// (set) Token: 0x0600312C RID: 12588 RVA: 0x00040FBD File Offset: 0x0003F1BD
	public bool revoked
	{
		get
		{
			bool result = MothershipApiPINVOKE.MothershipMuteData_revoked_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipMuteData_revoked_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600312E RID: 12590 RVA: 0x00040FF2 File Offset: 0x0003F1F2
	public bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipMuteData_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600312F RID: 12591 RVA: 0x0004100D File Offset: 0x0003F20D
	public MothershipMuteData() : this(MothershipApiPINVOKE.new_MothershipMuteData(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003C6 RID: 966
	private HandleRef swigCPtr;
}
