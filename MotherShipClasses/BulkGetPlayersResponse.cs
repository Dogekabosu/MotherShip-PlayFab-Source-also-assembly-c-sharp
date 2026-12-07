using System;
using System.Runtime.InteropServices;

// Token: 0x02000024 RID: 36
public class BulkGetPlayersResponse : MothershipResponse
{
	// Token: 0x06000217 RID: 535 RVA: 0x00007C94 File Offset: 0x00005E94
	internal BulkGetPlayersResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.BulkGetPlayersResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000218 RID: 536 RVA: 0x00007CB0 File Offset: 0x00005EB0
	internal static HandleRef getCPtr(BulkGetPlayersResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00007CC7 File Offset: 0x00005EC7
	internal static HandleRef swigRelease(BulkGetPlayersResponse obj)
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

	// Token: 0x0600021A RID: 538 RVA: 0x00007D00 File Offset: 0x00005F00
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_BulkGetPlayersResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600021B RID: 539 RVA: 0x00007D80 File Offset: 0x00005F80
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.BulkGetPlayersResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600021C RID: 540 RVA: 0x00007D9C File Offset: 0x00005F9C
	public static BulkGetPlayersResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.BulkGetPlayersResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		BulkGetPlayersResponse result = (intPtr == IntPtr.Zero) ? null : new BulkGetPlayersResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000049 RID: 73
	// (get) Token: 0x0600021E RID: 542 RVA: 0x00007DFC File Offset: 0x00005FFC
	// (set) Token: 0x0600021D RID: 541 RVA: 0x00007DD9 File Offset: 0x00005FD9
	public PlayerIdentityVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.BulkGetPlayersResponse_Results_get(this.swigCPtr);
			PlayerIdentityVector result = (intPtr == IntPtr.Zero) ? null : new PlayerIdentityVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.BulkGetPlayersResponse_Results_set(this.swigCPtr, PlayerIdentityVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600021F RID: 543 RVA: 0x00007E39 File Offset: 0x00006039
	public BulkGetPlayersResponse() : this(MothershipApiPINVOKE.new_BulkGetPlayersResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000054 RID: 84
	private HandleRef swigCPtr;
}
