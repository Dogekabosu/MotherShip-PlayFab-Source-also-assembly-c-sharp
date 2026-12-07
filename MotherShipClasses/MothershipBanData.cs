using System;
using System.Runtime.InteropServices;

// Token: 0x0200018B RID: 395
public class MothershipBanData : MothershipResponse
{
	// Token: 0x06002F0C RID: 12044 RVA: 0x0003C194 File Offset: 0x0003A394
	internal MothershipBanData(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipBanData_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06002F0D RID: 12045 RVA: 0x0003C1B0 File Offset: 0x0003A3B0
	internal static HandleRef getCPtr(MothershipBanData obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06002F0E RID: 12046 RVA: 0x0003C1C7 File Offset: 0x0003A3C7
	internal static HandleRef swigRelease(MothershipBanData obj)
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

	// Token: 0x06002F0F RID: 12047 RVA: 0x0003C200 File Offset: 0x0003A400
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipBanData(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170002D0 RID: 720
	// (get) Token: 0x06002F11 RID: 12049 RVA: 0x0003C29B File Offset: 0x0003A49B
	// (set) Token: 0x06002F10 RID: 12048 RVA: 0x0003C280 File Offset: 0x0003A480
	public string ban_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipBanData_ban_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipBanData_ban_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002D1 RID: 721
	// (get) Token: 0x06002F13 RID: 12051 RVA: 0x0003C2D0 File Offset: 0x0003A4D0
	// (set) Token: 0x06002F12 RID: 12050 RVA: 0x0003C2B5 File Offset: 0x0003A4B5
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipBanData_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipBanData_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002D2 RID: 722
	// (get) Token: 0x06002F15 RID: 12053 RVA: 0x0003C305 File Offset: 0x0003A505
	// (set) Token: 0x06002F14 RID: 12052 RVA: 0x0003C2EA File Offset: 0x0003A4EA
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipBanData_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipBanData_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002D3 RID: 723
	// (get) Token: 0x06002F17 RID: 12055 RVA: 0x0003C33A File Offset: 0x0003A53A
	// (set) Token: 0x06002F16 RID: 12054 RVA: 0x0003C31F File Offset: 0x0003A51F
	public bool org_wide
	{
		get
		{
			bool result = MothershipApiPINVOKE.MothershipBanData_org_wide_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipBanData_org_wide_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002D4 RID: 724
	// (get) Token: 0x06002F19 RID: 12057 RVA: 0x0003C36F File Offset: 0x0003A56F
	// (set) Token: 0x06002F18 RID: 12056 RVA: 0x0003C354 File Offset: 0x0003A554
	public string player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipBanData_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipBanData_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002D5 RID: 725
	// (get) Token: 0x06002F1B RID: 12059 RVA: 0x0003C3A4 File Offset: 0x0003A5A4
	// (set) Token: 0x06002F1A RID: 12058 RVA: 0x0003C389 File Offset: 0x0003A589
	public string created_by
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipBanData_created_by_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipBanData_created_by_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002D6 RID: 726
	// (get) Token: 0x06002F1D RID: 12061 RVA: 0x0003C3D9 File Offset: 0x0003A5D9
	// (set) Token: 0x06002F1C RID: 12060 RVA: 0x0003C3BE File Offset: 0x0003A5BE
	public string created_at
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipBanData_created_at_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipBanData_created_at_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002D7 RID: 727
	// (get) Token: 0x06002F1F RID: 12063 RVA: 0x0003C40E File Offset: 0x0003A60E
	// (set) Token: 0x06002F1E RID: 12062 RVA: 0x0003C3F3 File Offset: 0x0003A5F3
	public string expires_at
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipBanData_expires_at_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipBanData_expires_at_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002D8 RID: 728
	// (get) Token: 0x06002F21 RID: 12065 RVA: 0x0003C443 File Offset: 0x0003A643
	// (set) Token: 0x06002F20 RID: 12064 RVA: 0x0003C428 File Offset: 0x0003A628
	public int duration_minutes
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipBanData_duration_minutes_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipBanData_duration_minutes_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002D9 RID: 729
	// (get) Token: 0x06002F23 RID: 12067 RVA: 0x0003C478 File Offset: 0x0003A678
	// (set) Token: 0x06002F22 RID: 12066 RVA: 0x0003C45D File Offset: 0x0003A65D
	public int category
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipBanData_category_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipBanData_category_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002DA RID: 730
	// (get) Token: 0x06002F25 RID: 12069 RVA: 0x0003C4AD File Offset: 0x0003A6AD
	// (set) Token: 0x06002F24 RID: 12068 RVA: 0x0003C492 File Offset: 0x0003A692
	public bool revoked
	{
		get
		{
			bool result = MothershipApiPINVOKE.MothershipBanData_revoked_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipBanData_revoked_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002DB RID: 731
	// (get) Token: 0x06002F27 RID: 12071 RVA: 0x0003C4E2 File Offset: 0x0003A6E2
	// (set) Token: 0x06002F26 RID: 12070 RVA: 0x0003C4C7 File Offset: 0x0003A6C7
	public string reason
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipBanData_reason_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipBanData_reason_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002DC RID: 732
	// (get) Token: 0x06002F29 RID: 12073 RVA: 0x0003C517 File Offset: 0x0003A717
	// (set) Token: 0x06002F28 RID: 12072 RVA: 0x0003C4FC File Offset: 0x0003A6FC
	public string metadata
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipBanData_metadata_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipBanData_metadata_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002DD RID: 733
	// (get) Token: 0x06002F2B RID: 12075 RVA: 0x0003C54C File Offset: 0x0003A74C
	// (set) Token: 0x06002F2A RID: 12074 RVA: 0x0003C531 File Offset: 0x0003A731
	public string mothership_player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipBanData_mothership_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipBanData_mothership_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06002F2C RID: 12076 RVA: 0x0003C566 File Offset: 0x0003A766
	public bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipBanData_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F2D RID: 12077 RVA: 0x0003C581 File Offset: 0x0003A781
	public bool ParseFromJson(SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t object_)
	{
		bool result = MothershipApiPINVOKE.MothershipBanData_ParseFromJson(this.swigCPtr, SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t.getCPtr(object_));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F2E RID: 12078 RVA: 0x0003C5A1 File Offset: 0x0003A7A1
	public MothershipBanData() : this(MothershipApiPINVOKE.new_MothershipBanData(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000391 RID: 913
	private HandleRef swigCPtr;
}
