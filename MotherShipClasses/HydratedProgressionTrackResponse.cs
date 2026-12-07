using System;
using System.Runtime.InteropServices;

// Token: 0x02000107 RID: 263
public class HydratedProgressionTrackResponse : MothershipResponse
{
	// Token: 0x06000BEB RID: 3051 RVA: 0x000264FF File Offset: 0x000246FF
	internal HydratedProgressionTrackResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.HydratedProgressionTrackResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000BEC RID: 3052 RVA: 0x0002651B File Offset: 0x0002471B
	internal static HandleRef getCPtr(HydratedProgressionTrackResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000BED RID: 3053 RVA: 0x00026532 File Offset: 0x00024732
	internal static HandleRef swigRelease(HydratedProgressionTrackResponse obj)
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

	// Token: 0x06000BEE RID: 3054 RVA: 0x0002656C File Offset: 0x0002476C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_HydratedProgressionTrackResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000BEF RID: 3055 RVA: 0x000265EC File Offset: 0x000247EC
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.HydratedProgressionTrackResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000BF0 RID: 3056 RVA: 0x00026608 File Offset: 0x00024808
	public static HydratedProgressionTrackResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.HydratedProgressionTrackResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		HydratedProgressionTrackResponse result = (intPtr == IntPtr.Zero) ? null : new HydratedProgressionTrackResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170001A2 RID: 418
	// (get) Token: 0x06000BF2 RID: 3058 RVA: 0x00026668 File Offset: 0x00024868
	// (set) Token: 0x06000BF1 RID: 3057 RVA: 0x00026645 File Offset: 0x00024845
	public ProgressionTrack Track
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.HydratedProgressionTrackResponse_Track_get(this.swigCPtr);
			ProgressionTrack result = (intPtr == IntPtr.Zero) ? null : new ProgressionTrack(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.HydratedProgressionTrackResponse_Track_set(this.swigCPtr, ProgressionTrack.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001A3 RID: 419
	// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x000266C8 File Offset: 0x000248C8
	// (set) Token: 0x06000BF3 RID: 3059 RVA: 0x000266A5 File Offset: 0x000248A5
	public TrackTriggerVector Triggers
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.HydratedProgressionTrackResponse_Triggers_get(this.swigCPtr);
			TrackTriggerVector result = (intPtr == IntPtr.Zero) ? null : new TrackTriggerVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.HydratedProgressionTrackResponse_Triggers_set(this.swigCPtr, TrackTriggerVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001A4 RID: 420
	// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x00026728 File Offset: 0x00024928
	// (set) Token: 0x06000BF5 RID: 3061 RVA: 0x00026705 File Offset: 0x00024905
	public TrackLevelVector Levels
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.HydratedProgressionTrackResponse_Levels_get(this.swigCPtr);
			TrackLevelVector result = (intPtr == IntPtr.Zero) ? null : new TrackLevelVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.HydratedProgressionTrackResponse_Levels_set(this.swigCPtr, TrackLevelVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000BF7 RID: 3063 RVA: 0x00026765 File Offset: 0x00024965
	public HydratedProgressionTrackResponse() : this(MothershipApiPINVOKE.new_HydratedProgressionTrackResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000271 RID: 625
	private HandleRef swigCPtr;
}
