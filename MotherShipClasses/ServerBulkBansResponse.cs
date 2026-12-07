using System;
using System.Runtime.InteropServices;

// Token: 0x02000218 RID: 536
public class ServerBulkBansResponse : MothershipResponse
{
	// Token: 0x060039AD RID: 14765 RVA: 0x000562E6 File Offset: 0x000544E6
	internal ServerBulkBansResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerBulkBansResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060039AE RID: 14766 RVA: 0x00056302 File Offset: 0x00054502
	internal static HandleRef getCPtr(ServerBulkBansResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060039AF RID: 14767 RVA: 0x00056319 File Offset: 0x00054519
	internal static HandleRef swigRelease(ServerBulkBansResponse obj)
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

	// Token: 0x060039B0 RID: 14768 RVA: 0x00056350 File Offset: 0x00054550
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerBulkBansResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170004D6 RID: 1238
	// (get) Token: 0x060039B2 RID: 14770 RVA: 0x000563F0 File Offset: 0x000545F0
	// (set) Token: 0x060039B1 RID: 14769 RVA: 0x000563D0 File Offset: 0x000545D0
	public MothershipBanDataVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ServerBulkBansResponse_Results_get(this.swigCPtr);
			MothershipBanDataVector result = (intPtr == IntPtr.Zero) ? null : new MothershipBanDataVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerBulkBansResponse_Results_set(this.swigCPtr, MothershipBanDataVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060039B3 RID: 14771 RVA: 0x0005642D File Offset: 0x0005462D
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ServerBulkBansResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060039B4 RID: 14772 RVA: 0x00056448 File Offset: 0x00054648
	public static ServerBulkBansResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ServerBulkBansResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ServerBulkBansResponse result = (intPtr == IntPtr.Zero) ? null : new ServerBulkBansResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060039B5 RID: 14773 RVA: 0x00056485 File Offset: 0x00054685
	public ServerBulkBansResponse() : this(MothershipApiPINVOKE.new_ServerBulkBansResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004CF RID: 1231
	private HandleRef swigCPtr;
}
