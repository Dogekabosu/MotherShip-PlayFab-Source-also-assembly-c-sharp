using System;
using System.Runtime.InteropServices;

// Token: 0x020000E3 RID: 227
public class GetProgressionTreesForPlayerResponse : MothershipResponse
{
	// Token: 0x06000A52 RID: 2642 RVA: 0x0002149B File Offset: 0x0001F69B
	internal GetProgressionTreesForPlayerResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetProgressionTreesForPlayerResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000A53 RID: 2643 RVA: 0x000214B7 File Offset: 0x0001F6B7
	internal static HandleRef getCPtr(GetProgressionTreesForPlayerResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000A54 RID: 2644 RVA: 0x000214CE File Offset: 0x0001F6CE
	internal static HandleRef swigRelease(GetProgressionTreesForPlayerResponse obj)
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

	// Token: 0x06000A55 RID: 2645 RVA: 0x00021508 File Offset: 0x0001F708
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetProgressionTreesForPlayerResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000A56 RID: 2646 RVA: 0x00021588 File Offset: 0x0001F788
	public override bool ParseFromResponseString(string response)
	{
		bool progressionTreesForPlayerResponse_ParseFromResponseString = MothershipApiPINVOKE.GetProgressionTreesForPlayerResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return progressionTreesForPlayerResponse_ParseFromResponseString;
	}

	// Token: 0x06000A57 RID: 2647 RVA: 0x000215A4 File Offset: 0x0001F7A4
	public static GetProgressionTreesForPlayerResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr progressionTreesForPlayerResponse_FromMothershipResponse = MothershipApiPINVOKE.GetProgressionTreesForPlayerResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		GetProgressionTreesForPlayerResponse result = (progressionTreesForPlayerResponse_FromMothershipResponse == IntPtr.Zero) ? null : new GetProgressionTreesForPlayerResponse(progressionTreesForPlayerResponse_FromMothershipResponse, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000179 RID: 377
	// (get) Token: 0x06000A59 RID: 2649 RVA: 0x00021604 File Offset: 0x0001F804
	// (set) Token: 0x06000A58 RID: 2648 RVA: 0x000215E1 File Offset: 0x0001F7E1
	public UserHydratedProgressionTreeVector Results
	{
		get
		{
			IntPtr progressionTreesForPlayerResponse_Results_get = MothershipApiPINVOKE.GetProgressionTreesForPlayerResponse_Results_get(this.swigCPtr);
			UserHydratedProgressionTreeVector result = (progressionTreesForPlayerResponse_Results_get == IntPtr.Zero) ? null : new UserHydratedProgressionTreeVector(progressionTreesForPlayerResponse_Results_get, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTreesForPlayerResponse_Results_set(this.swigCPtr, UserHydratedProgressionTreeVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000A5A RID: 2650 RVA: 0x00021641 File Offset: 0x0001F841
	public GetProgressionTreesForPlayerResponse() : this(MothershipApiPINVOKE.new_GetProgressionTreesForPlayerResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000220 RID: 544
	private HandleRef swigCPtr;

	// Token: 0x04000221 RID: 545
	public static readonly string Results_name = MothershipApiPINVOKE.GetProgressionTreesForPlayerResponse_Results_name_get();
}
