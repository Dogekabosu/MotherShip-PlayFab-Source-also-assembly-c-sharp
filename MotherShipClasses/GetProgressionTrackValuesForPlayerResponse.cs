using System;
using System.Runtime.InteropServices;

// Token: 0x020000DD RID: 221
public class GetProgressionTrackValuesForPlayerResponse : MothershipResponse
{
	// Token: 0x06000A11 RID: 2577 RVA: 0x0002074B File Offset: 0x0001E94B
	internal GetProgressionTrackValuesForPlayerResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000A12 RID: 2578 RVA: 0x00020767 File Offset: 0x0001E967
	internal static HandleRef getCPtr(GetProgressionTrackValuesForPlayerResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000A13 RID: 2579 RVA: 0x0002077E File Offset: 0x0001E97E
	internal static HandleRef swigRelease(GetProgressionTrackValuesForPlayerResponse obj)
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

	// Token: 0x06000A14 RID: 2580 RVA: 0x000207B8 File Offset: 0x0001E9B8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetProgressionTrackValuesForPlayerResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000A15 RID: 2581 RVA: 0x00020838 File Offset: 0x0001EA38
	public override bool ParseFromResponseString(string response)
	{
		bool progressionTrackValuesForPlayerResponse_ParseFromResponseString = MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return progressionTrackValuesForPlayerResponse_ParseFromResponseString;
	}

	// Token: 0x06000A16 RID: 2582 RVA: 0x00020854 File Offset: 0x0001EA54
	public static GetProgressionTrackValuesForPlayerResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr progressionTrackValuesForPlayerResponse_FromMothershipResponse = MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		GetProgressionTrackValuesForPlayerResponse result = (progressionTrackValuesForPlayerResponse_FromMothershipResponse == IntPtr.Zero) ? null : new GetProgressionTrackValuesForPlayerResponse(progressionTrackValuesForPlayerResponse_FromMothershipResponse, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000170 RID: 368
	// (get) Token: 0x06000A18 RID: 2584 RVA: 0x000208B4 File Offset: 0x0001EAB4
	// (set) Token: 0x06000A17 RID: 2583 RVA: 0x00020891 File Offset: 0x0001EA91
	public UserHydratedProgressionTrackVector Results
	{
		get
		{
			IntPtr progressionTrackValuesForPlayerResponse_Results_get = MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerResponse_Results_get(this.swigCPtr);
			UserHydratedProgressionTrackVector result = (progressionTrackValuesForPlayerResponse_Results_get == IntPtr.Zero) ? null : new UserHydratedProgressionTrackVector(progressionTrackValuesForPlayerResponse_Results_get, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerResponse_Results_set(this.swigCPtr, UserHydratedProgressionTrackVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000A19 RID: 2585 RVA: 0x000208F1 File Offset: 0x0001EAF1
	public GetProgressionTrackValuesForPlayerResponse() : this(MothershipApiPINVOKE.new_GetProgressionTrackValuesForPlayerResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000210 RID: 528
	private HandleRef swigCPtr;

	// Token: 0x04000211 RID: 529
	public static readonly string Results_name = MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerResponse_Results_name_get();
}
