using System;
using System.Runtime.InteropServices;

// Token: 0x0200016C RID: 364
public class ListUsersResponse : MothershipResponse
{
	// Token: 0x0600113D RID: 4413 RVA: 0x00035CCE File Offset: 0x00033ECE
	internal ListUsersResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListUsersResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600113E RID: 4414 RVA: 0x00035CEA File Offset: 0x00033EEA
	internal static HandleRef getCPtr(ListUsersResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600113F RID: 4415 RVA: 0x00035D01 File Offset: 0x00033F01
	internal static HandleRef swigRelease(ListUsersResponse obj)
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

	// Token: 0x06001140 RID: 4416 RVA: 0x00035D38 File Offset: 0x00033F38
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListUsersResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06001141 RID: 4417 RVA: 0x00035DB8 File Offset: 0x00033FB8
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListUsersResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06001142 RID: 4418 RVA: 0x00035DD4 File Offset: 0x00033FD4
	public static ListUsersResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListUsersResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListUsersResponse result = (intPtr == IntPtr.Zero) ? null : new ListUsersResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000261 RID: 609
	// (get) Token: 0x06001144 RID: 4420 RVA: 0x00035E34 File Offset: 0x00034034
	// (set) Token: 0x06001143 RID: 4419 RVA: 0x00035E11 File Offset: 0x00034011
	public PlayerIdentityVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListUsersResponse_Results_get(this.swigCPtr);
			PlayerIdentityVector result = (intPtr == IntPtr.Zero) ? null : new PlayerIdentityVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListUsersResponse_Results_set(this.swigCPtr, PlayerIdentityVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06001145 RID: 4421 RVA: 0x00035E71 File Offset: 0x00034071
	public ListUsersResponse() : this(MothershipApiPINVOKE.new_ListUsersResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000348 RID: 840
	private HandleRef swigCPtr;
}
