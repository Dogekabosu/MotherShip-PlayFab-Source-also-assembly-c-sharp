using System;
using System.Runtime.InteropServices;

// Token: 0x0200023C RID: 572
public class SingleMuteResponse : MothershipResponse
{
	// Token: 0x06003B5F RID: 15199 RVA: 0x0005B350 File Offset: 0x00059550
	internal SingleMuteResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SingleMuteResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003B60 RID: 15200 RVA: 0x0005B36C File Offset: 0x0005956C
	internal static HandleRef getCPtr(SingleMuteResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003B61 RID: 15201 RVA: 0x0005B383 File Offset: 0x00059583
	internal static HandleRef swigRelease(SingleMuteResponse obj)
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

	// Token: 0x06003B62 RID: 15202 RVA: 0x0005B3BC File Offset: 0x000595BC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SingleMuteResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700051F RID: 1311
	// (get) Token: 0x06003B64 RID: 15204 RVA: 0x0005B45C File Offset: 0x0005965C
	// (set) Token: 0x06003B63 RID: 15203 RVA: 0x0005B43C File Offset: 0x0005963C
	public MothershipMuteData Mute
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.SingleMuteResponse_Mute_get(this.swigCPtr);
			MothershipMuteData result = (intPtr == IntPtr.Zero) ? null : new MothershipMuteData(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SingleMuteResponse_Mute_set(this.swigCPtr, MothershipMuteData.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003B65 RID: 15205 RVA: 0x0005B499 File Offset: 0x00059699
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.SingleMuteResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003B66 RID: 15206 RVA: 0x0005B4B4 File Offset: 0x000596B4
	public static SingleMuteResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.SingleMuteResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		SingleMuteResponse result = (intPtr == IntPtr.Zero) ? null : new SingleMuteResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003B67 RID: 15207 RVA: 0x0005B4F1 File Offset: 0x000596F1
	public SingleMuteResponse() : this(MothershipApiPINVOKE.new_SingleMuteResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400051C RID: 1308
	private HandleRef swigCPtr;
}
