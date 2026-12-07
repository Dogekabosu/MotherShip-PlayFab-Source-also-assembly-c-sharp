using System;
using System.Runtime.InteropServices;

// Token: 0x02000029 RID: 41
public class ChangeCommitStatusOfOfferBindingsResponse : MothershipResponse
{
	// Token: 0x0600024F RID: 591 RVA: 0x00008714 File Offset: 0x00006914
	internal ChangeCommitStatusOfOfferBindingsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000250 RID: 592 RVA: 0x00008730 File Offset: 0x00006930
	internal static HandleRef getCPtr(ChangeCommitStatusOfOfferBindingsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000251 RID: 593 RVA: 0x00008747 File Offset: 0x00006947
	internal static HandleRef swigRelease(ChangeCommitStatusOfOfferBindingsResponse obj)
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

	// Token: 0x06000252 RID: 594 RVA: 0x00008780 File Offset: 0x00006980
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ChangeCommitStatusOfOfferBindingsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000253 RID: 595 RVA: 0x00008800 File Offset: 0x00006A00
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000254 RID: 596 RVA: 0x0000881C File Offset: 0x00006A1C
	public static ChangeCommitStatusOfOfferBindingsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ChangeCommitStatusOfOfferBindingsResponse result = (intPtr == IntPtr.Zero) ? null : new ChangeCommitStatusOfOfferBindingsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000053 RID: 83
	// (get) Token: 0x06000256 RID: 598 RVA: 0x0000887C File Offset: 0x00006A7C
	// (set) Token: 0x06000255 RID: 597 RVA: 0x00008859 File Offset: 0x00006A59
	public OfferBindingVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsResponse_Results_get(this.swigCPtr);
			OfferBindingVector result = (intPtr == IntPtr.Zero) ? null : new OfferBindingVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsResponse_Results_set(this.swigCPtr, OfferBindingVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000257 RID: 599 RVA: 0x000088B9 File Offset: 0x00006AB9
	public ChangeCommitStatusOfOfferBindingsResponse() : this(MothershipApiPINVOKE.new_ChangeCommitStatusOfOfferBindingsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400005D RID: 93
	private HandleRef swigCPtr;

	// Token: 0x0400005E RID: 94
	public static readonly string Results_name = MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsResponse_Results_name_get();
}
