using System;
using System.Runtime.InteropServices;

// Token: 0x020000D8 RID: 216
public class GetProgressionTrackBindingsResponse : MothershipResponse
{
	// Token: 0x060009DE RID: 2526 RVA: 0x0001FBF7 File Offset: 0x0001DDF7
	internal GetProgressionTrackBindingsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetProgressionTrackBindingsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060009DF RID: 2527 RVA: 0x0001FC13 File Offset: 0x0001DE13
	internal static HandleRef getCPtr(GetProgressionTrackBindingsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060009E0 RID: 2528 RVA: 0x0001FC2A File Offset: 0x0001DE2A
	internal static HandleRef swigRelease(GetProgressionTrackBindingsResponse obj)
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

	// Token: 0x060009E1 RID: 2529 RVA: 0x0001FC64 File Offset: 0x0001DE64
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetProgressionTrackBindingsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060009E2 RID: 2530 RVA: 0x0001FCE4 File Offset: 0x0001DEE4
	public override bool ParseFromResponseString(string response)
	{
		bool progressionTrackBindingsResponse_ParseFromResponseString = MothershipApiPINVOKE.GetProgressionTrackBindingsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return progressionTrackBindingsResponse_ParseFromResponseString;
	}

	// Token: 0x060009E3 RID: 2531 RVA: 0x0001FD00 File Offset: 0x0001DF00
	public static GetProgressionTrackBindingsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr progressionTrackBindingsResponse_FromMothershipResponse = MothershipApiPINVOKE.GetProgressionTrackBindingsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		GetProgressionTrackBindingsResponse result = (progressionTrackBindingsResponse_FromMothershipResponse == IntPtr.Zero) ? null : new GetProgressionTrackBindingsResponse(progressionTrackBindingsResponse_FromMothershipResponse, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700016B RID: 363
	// (get) Token: 0x060009E5 RID: 2533 RVA: 0x0001FD60 File Offset: 0x0001DF60
	// (set) Token: 0x060009E4 RID: 2532 RVA: 0x0001FD3D File Offset: 0x0001DF3D
	public ProgressionTrackBindingVector Results
	{
		get
		{
			IntPtr progressionTrackBindingsResponse_Results_get = MothershipApiPINVOKE.GetProgressionTrackBindingsResponse_Results_get(this.swigCPtr);
			ProgressionTrackBindingVector result = (progressionTrackBindingsResponse_Results_get == IntPtr.Zero) ? null : new ProgressionTrackBindingVector(progressionTrackBindingsResponse_Results_get, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTrackBindingsResponse_Results_set(this.swigCPtr, ProgressionTrackBindingVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060009E6 RID: 2534 RVA: 0x0001FD9D File Offset: 0x0001DF9D
	public GetProgressionTrackBindingsResponse() : this(MothershipApiPINVOKE.new_GetProgressionTrackBindingsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000201 RID: 513
	private HandleRef swigCPtr;

	// Token: 0x04000202 RID: 514
	public static readonly string Results_name = MothershipApiPINVOKE.GetProgressionTrackBindingsResponse_Results_name_get();
}
