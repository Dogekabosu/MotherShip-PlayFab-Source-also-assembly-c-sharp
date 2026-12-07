using System;
using System.Runtime.InteropServices;

// Token: 0x020001EC RID: 492
public class PrerequisiteLevel : IDisposable
{
	// Token: 0x06003700 RID: 14080 RVA: 0x0004EE27 File Offset: 0x0004D027
	internal PrerequisiteLevel(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003701 RID: 14081 RVA: 0x0004EE43 File Offset: 0x0004D043
	internal static HandleRef getCPtr(PrerequisiteLevel obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003702 RID: 14082 RVA: 0x0004EE5A File Offset: 0x0004D05A
	internal static HandleRef swigRelease(PrerequisiteLevel obj)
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

	// Token: 0x06003703 RID: 14083 RVA: 0x0004EE94 File Offset: 0x0004D094
	~PrerequisiteLevel()
	{
		this.Dispose(false);
	}

	// Token: 0x06003704 RID: 14084 RVA: 0x0004EEC4 File Offset: 0x0004D0C4
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003705 RID: 14085 RVA: 0x0004EED4 File Offset: 0x0004D0D4
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_PrerequisiteLevel(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000466 RID: 1126
	// (get) Token: 0x06003707 RID: 14087 RVA: 0x0004EF67 File Offset: 0x0004D167
	// (set) Token: 0x06003706 RID: 14086 RVA: 0x0004EF4C File Offset: 0x0004D14C
	public string track_id
	{
		get
		{
			string result = MothershipApiPINVOKE.PrerequisiteLevel_track_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.PrerequisiteLevel_track_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000467 RID: 1127
	// (get) Token: 0x06003709 RID: 14089 RVA: 0x0004EF9C File Offset: 0x0004D19C
	// (set) Token: 0x06003708 RID: 14088 RVA: 0x0004EF81 File Offset: 0x0004D181
	public string level_id
	{
		get
		{
			string result = MothershipApiPINVOKE.PrerequisiteLevel_level_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.PrerequisiteLevel_level_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000468 RID: 1128
	// (get) Token: 0x0600370B RID: 14091 RVA: 0x0004EFD1 File Offset: 0x0004D1D1
	// (set) Token: 0x0600370A RID: 14090 RVA: 0x0004EFB6 File Offset: 0x0004D1B6
	public string track_name
	{
		get
		{
			string result = MothershipApiPINVOKE.PrerequisiteLevel_track_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.PrerequisiteLevel_track_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000469 RID: 1129
	// (get) Token: 0x0600370D RID: 14093 RVA: 0x0004F006 File Offset: 0x0004D206
	// (set) Token: 0x0600370C RID: 14092 RVA: 0x0004EFEB File Offset: 0x0004D1EB
	public string level_name
	{
		get
		{
			string result = MothershipApiPINVOKE.PrerequisiteLevel_level_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.PrerequisiteLevel_level_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700046A RID: 1130
	// (get) Token: 0x0600370F RID: 14095 RVA: 0x0004F03B File Offset: 0x0004D23B
	// (set) Token: 0x0600370E RID: 14094 RVA: 0x0004F020 File Offset: 0x0004D220
	public int required_progression
	{
		get
		{
			int result = MothershipApiPINVOKE.PrerequisiteLevel_required_progression_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.PrerequisiteLevel_required_progression_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003710 RID: 14096 RVA: 0x0004F055 File Offset: 0x0004D255
	public bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.PrerequisiteLevel_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003711 RID: 14097 RVA: 0x0004F070 File Offset: 0x0004D270
	public bool ToJson(SWIGTYPE_p_rapidjson__Value prerequisiteLevel, SWIGTYPE_p_rapidjson__Document body)
	{
		bool result = MothershipApiPINVOKE.PrerequisiteLevel_ToJson(this.swigCPtr, SWIGTYPE_p_rapidjson__Value.getCPtr(prerequisiteLevel), SWIGTYPE_p_rapidjson__Document.getCPtr(body));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003712 RID: 14098 RVA: 0x0004F096 File Offset: 0x0004D296
	public PrerequisiteLevel() : this(MothershipApiPINVOKE.new_PrerequisiteLevel(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000474 RID: 1140
	private HandleRef swigCPtr;

	// Token: 0x04000475 RID: 1141
	protected bool swigCMemOwn;
}
