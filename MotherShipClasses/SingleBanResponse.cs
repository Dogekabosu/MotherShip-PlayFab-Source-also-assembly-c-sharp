using System;
using System.Runtime.InteropServices;

// Token: 0x0200023B RID: 571
public class SingleBanResponse : MothershipResponse
{
	// Token: 0x06003B56 RID: 15190 RVA: 0x0005B193 File Offset: 0x00059393
	internal SingleBanResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SingleBanResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003B57 RID: 15191 RVA: 0x0005B1AF File Offset: 0x000593AF
	internal static HandleRef getCPtr(SingleBanResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003B58 RID: 15192 RVA: 0x0005B1C6 File Offset: 0x000593C6
	internal static HandleRef swigRelease(SingleBanResponse obj)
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

	// Token: 0x06003B59 RID: 15193 RVA: 0x0005B200 File Offset: 0x00059400
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SingleBanResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700051E RID: 1310
	// (get) Token: 0x06003B5B RID: 15195 RVA: 0x0005B2A0 File Offset: 0x000594A0
	// (set) Token: 0x06003B5A RID: 15194 RVA: 0x0005B280 File Offset: 0x00059480
	public MothershipBanData Ban
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.SingleBanResponse_Ban_get(this.swigCPtr);
			MothershipBanData result = (intPtr == IntPtr.Zero) ? null : new MothershipBanData(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SingleBanResponse_Ban_set(this.swigCPtr, MothershipBanData.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003B5C RID: 15196 RVA: 0x0005B2DD File Offset: 0x000594DD
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.SingleBanResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003B5D RID: 15197 RVA: 0x0005B2F8 File Offset: 0x000594F8
	public static SingleBanResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.SingleBanResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		SingleBanResponse result = (intPtr == IntPtr.Zero) ? null : new SingleBanResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003B5E RID: 15198 RVA: 0x0005B335 File Offset: 0x00059535
	public SingleBanResponse() : this(MothershipApiPINVOKE.new_SingleBanResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400051B RID: 1307
	private HandleRef swigCPtr;
}
