using System;
using System.Runtime.InteropServices;

// Token: 0x020002C1 RID: 705
public class UserHydratedProgressionTrackResponse : MothershipResponse
{
	// Token: 0x060042F5 RID: 17141 RVA: 0x0006FA1F File Offset: 0x0006DC1F
	internal UserHydratedProgressionTrackResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060042F6 RID: 17142 RVA: 0x0006FA3B File Offset: 0x0006DC3B
	internal static HandleRef getCPtr(UserHydratedProgressionTrackResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060042F7 RID: 17143 RVA: 0x0006FA52 File Offset: 0x0006DC52
	internal static HandleRef swigRelease(UserHydratedProgressionTrackResponse obj)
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

	// Token: 0x060042F8 RID: 17144 RVA: 0x0006FA8C File Offset: 0x0006DC8C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UserHydratedProgressionTrackResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000649 RID: 1609
	// (get) Token: 0x060042FA RID: 17146 RVA: 0x0006FB2C File Offset: 0x0006DD2C
	// (set) Token: 0x060042F9 RID: 17145 RVA: 0x0006FB0C File Offset: 0x0006DD0C
	public ProgressionTrack Track
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_Track_get(this.swigCPtr);
			ProgressionTrack result = (intPtr == IntPtr.Zero) ? null : new ProgressionTrack(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_Track_set(this.swigCPtr, ProgressionTrack.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700064A RID: 1610
	// (get) Token: 0x060042FC RID: 17148 RVA: 0x0006FB8C File Offset: 0x0006DD8C
	// (set) Token: 0x060042FB RID: 17147 RVA: 0x0006FB69 File Offset: 0x0006DD69
	public TrackTriggerVector Triggers
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_Triggers_get(this.swigCPtr);
			TrackTriggerVector result = (intPtr == IntPtr.Zero) ? null : new TrackTriggerVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_Triggers_set(this.swigCPtr, TrackTriggerVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700064B RID: 1611
	// (get) Token: 0x060042FE RID: 17150 RVA: 0x0006FBEC File Offset: 0x0006DDEC
	// (set) Token: 0x060042FD RID: 17149 RVA: 0x0006FBC9 File Offset: 0x0006DDC9
	public TrackLevelVector Levels
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_Levels_get(this.swigCPtr);
			TrackLevelVector result = (intPtr == IntPtr.Zero) ? null : new TrackLevelVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_Levels_set(this.swigCPtr, TrackLevelVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700064C RID: 1612
	// (get) Token: 0x06004300 RID: 17152 RVA: 0x0006FC44 File Offset: 0x0006DE44
	// (set) Token: 0x060042FF RID: 17151 RVA: 0x0006FC29 File Offset: 0x0006DE29
	public int Progress
	{
		get
		{
			int result = MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_Progress_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_Progress_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700064D RID: 1613
	// (get) Token: 0x06004302 RID: 17154 RVA: 0x0006FC79 File Offset: 0x0006DE79
	// (set) Token: 0x06004301 RID: 17153 RVA: 0x0006FC5E File Offset: 0x0006DE5E
	public string CurrentLevelName
	{
		get
		{
			string result = MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_CurrentLevelName_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_CurrentLevelName_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700064E RID: 1614
	// (get) Token: 0x06004304 RID: 17156 RVA: 0x0006FCAE File Offset: 0x0006DEAE
	// (set) Token: 0x06004303 RID: 17155 RVA: 0x0006FC93 File Offset: 0x0006DE93
	public string CurrentLevelId
	{
		get
		{
			string result = MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_CurrentLevelId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_CurrentLevelId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700064F RID: 1615
	// (get) Token: 0x06004306 RID: 17158 RVA: 0x0006FCE3 File Offset: 0x0006DEE3
	// (set) Token: 0x06004305 RID: 17157 RVA: 0x0006FCC8 File Offset: 0x0006DEC8
	public string PlayerId
	{
		get
		{
			string result = MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_PlayerId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_PlayerId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000650 RID: 1616
	// (get) Token: 0x06004308 RID: 17160 RVA: 0x0006FD18 File Offset: 0x0006DF18
	// (set) Token: 0x06004307 RID: 17159 RVA: 0x0006FCFD File Offset: 0x0006DEFD
	public string LastUpdated
	{
		get
		{
			string result = MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_LastUpdated_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_LastUpdated_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000651 RID: 1617
	// (get) Token: 0x0600430A RID: 17162 RVA: 0x0006FD4D File Offset: 0x0006DF4D
	// (set) Token: 0x06004309 RID: 17161 RVA: 0x0006FD32 File Offset: 0x0006DF32
	public bool InventoryRefreshRequired
	{
		get
		{
			bool result = MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_InventoryRefreshRequired_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_InventoryRefreshRequired_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600430B RID: 17163 RVA: 0x0006FD68 File Offset: 0x0006DF68
	public static UserHydratedProgressionTrackResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		UserHydratedProgressionTrackResponse result = (intPtr == IntPtr.Zero) ? null : new UserHydratedProgressionTrackResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600430C RID: 17164 RVA: 0x0006FDA5 File Offset: 0x0006DFA5
	public override bool ParseFromResponseString(string string_)
	{
		bool result = MothershipApiPINVOKE.UserHydratedProgressionTrackResponse_ParseFromResponseString(this.swigCPtr, string_);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600430D RID: 17165 RVA: 0x0006FDC0 File Offset: 0x0006DFC0
	public UserHydratedProgressionTrackResponse() : this(MothershipApiPINVOKE.new_UserHydratedProgressionTrackResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000610 RID: 1552
	private HandleRef swigCPtr;
}
