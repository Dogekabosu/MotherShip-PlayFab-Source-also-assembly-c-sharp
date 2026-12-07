using System;
using System.Runtime.InteropServices;

// Token: 0x020000EC RID: 236
public class GetSingleProgressionTrackBindingResponse : MothershipResponse
{
	// Token: 0x06000AAA RID: 2730 RVA: 0x000226CC File Offset: 0x000208CC
	internal GetSingleProgressionTrackBindingResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetSingleProgressionTrackBindingResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000AAB RID: 2731 RVA: 0x000226E8 File Offset: 0x000208E8
	internal static HandleRef getCPtr(GetSingleProgressionTrackBindingResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000AAC RID: 2732 RVA: 0x000226FF File Offset: 0x000208FF
	internal static HandleRef swigRelease(GetSingleProgressionTrackBindingResponse obj)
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

	// Token: 0x06000AAD RID: 2733 RVA: 0x00022738 File Offset: 0x00020938
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetSingleProgressionTrackBindingResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000AAE RID: 2734 RVA: 0x000227B8 File Offset: 0x000209B8
	public override bool ParseFromResponseString(string response)
	{
		bool singleProgressionTrackBindingResponse_ParseFromResponseString = MothershipApiPINVOKE.GetSingleProgressionTrackBindingResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return singleProgressionTrackBindingResponse_ParseFromResponseString;
	}

	// Token: 0x06000AAF RID: 2735 RVA: 0x000227D4 File Offset: 0x000209D4
	public static GetSingleProgressionTrackBindingResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr singleProgressionTrackBindingResponse_FromMothershipResponse = MothershipApiPINVOKE.GetSingleProgressionTrackBindingResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		GetSingleProgressionTrackBindingResponse result = (singleProgressionTrackBindingResponse_FromMothershipResponse == IntPtr.Zero) ? null : new GetSingleProgressionTrackBindingResponse(singleProgressionTrackBindingResponse_FromMothershipResponse, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000183 RID: 387
	// (get) Token: 0x06000AB1 RID: 2737 RVA: 0x00022834 File Offset: 0x00020A34
	// (set) Token: 0x06000AB0 RID: 2736 RVA: 0x00022811 File Offset: 0x00020A11
	public ProgressionTrackBindingResponse Results
	{
		get
		{
			IntPtr singleProgressionTrackBindingResponse_Results_get = MothershipApiPINVOKE.GetSingleProgressionTrackBindingResponse_Results_get(this.swigCPtr);
			ProgressionTrackBindingResponse result = (singleProgressionTrackBindingResponse_Results_get == IntPtr.Zero) ? null : new ProgressionTrackBindingResponse(singleProgressionTrackBindingResponse_Results_get, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GetSingleProgressionTrackBindingResponse_Results_set(this.swigCPtr, ProgressionTrackBindingResponse.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000AB2 RID: 2738 RVA: 0x00022871 File Offset: 0x00020A71
	public GetSingleProgressionTrackBindingResponse() : this(MothershipApiPINVOKE.new_GetSingleProgressionTrackBindingResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000233 RID: 563
	private HandleRef swigCPtr;

	// Token: 0x04000234 RID: 564
	public static readonly string Results_name = MothershipApiPINVOKE.GetSingleProgressionTrackBindingResponse_Results_name_get();
}
