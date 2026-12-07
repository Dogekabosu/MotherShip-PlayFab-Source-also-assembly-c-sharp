using System;
using System.Runtime.InteropServices;

// Token: 0x020000A4 RID: 164
public class ExplicitAccountLinkResponse : MothershipResponse
{
	// Token: 0x060007C2 RID: 1986 RVA: 0x00019222 File Offset: 0x00017422
	internal ExplicitAccountLinkResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ExplicitAccountLinkResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060007C3 RID: 1987 RVA: 0x0001923E File Offset: 0x0001743E
	internal static HandleRef getCPtr(ExplicitAccountLinkResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060007C4 RID: 1988 RVA: 0x00019255 File Offset: 0x00017455
	internal static HandleRef swigRelease(ExplicitAccountLinkResponse obj)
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

	// Token: 0x060007C5 RID: 1989 RVA: 0x0001928C File Offset: 0x0001748C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ExplicitAccountLinkResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x0001930C File Offset: 0x0001750C
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ExplicitAccountLinkResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x00019328 File Offset: 0x00017528
	public static ExplicitAccountLinkResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ExplicitAccountLinkResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ExplicitAccountLinkResponse result = (intPtr == IntPtr.Zero) ? null : new ExplicitAccountLinkResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700012D RID: 301
	// (get) Token: 0x060007C9 RID: 1993 RVA: 0x00019388 File Offset: 0x00017588
	// (set) Token: 0x060007C8 RID: 1992 RVA: 0x00019365 File Offset: 0x00017565
	public PlayerIdentityVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ExplicitAccountLinkResponse_Results_get(this.swigCPtr);
			PlayerIdentityVector result = (intPtr == IntPtr.Zero) ? null : new PlayerIdentityVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ExplicitAccountLinkResponse_Results_set(this.swigCPtr, PlayerIdentityVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060007CA RID: 1994 RVA: 0x000193C5 File Offset: 0x000175C5
	public ExplicitAccountLinkResponse() : this(MothershipApiPINVOKE.new_ExplicitAccountLinkResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000189 RID: 393
	private HandleRef swigCPtr;
}
