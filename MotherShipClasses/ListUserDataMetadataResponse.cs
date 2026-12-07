using System;
using System.Runtime.InteropServices;

// Token: 0x02000167 RID: 359
public class ListUserDataMetadataResponse : MothershipResponse
{
	// Token: 0x0600110A RID: 4362 RVA: 0x00035341 File Offset: 0x00033541
	internal ListUserDataMetadataResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListUserDataMetadataResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600110B RID: 4363 RVA: 0x0003535D File Offset: 0x0003355D
	internal static HandleRef getCPtr(ListUserDataMetadataResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600110C RID: 4364 RVA: 0x00035374 File Offset: 0x00033574
	internal static HandleRef swigRelease(ListUserDataMetadataResponse obj)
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

	// Token: 0x0600110D RID: 4365 RVA: 0x000353AC File Offset: 0x000335AC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListUserDataMetadataResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600110E RID: 4366 RVA: 0x0003542C File Offset: 0x0003362C
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListUserDataMetadataResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600110F RID: 4367 RVA: 0x00035448 File Offset: 0x00033648
	public static ListUserDataMetadataResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListUserDataMetadataResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListUserDataMetadataResponse result = (intPtr == IntPtr.Zero) ? null : new ListUserDataMetadataResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000259 RID: 601
	// (get) Token: 0x06001111 RID: 4369 RVA: 0x000354A8 File Offset: 0x000336A8
	// (set) Token: 0x06001110 RID: 4368 RVA: 0x00035485 File Offset: 0x00033685
	public UserDataMetadataShortVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListUserDataMetadataResponse_Results_get(this.swigCPtr);
			UserDataMetadataShortVector result = (intPtr == IntPtr.Zero) ? null : new UserDataMetadataShortVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListUserDataMetadataResponse_Results_set(this.swigCPtr, UserDataMetadataShortVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06001112 RID: 4370 RVA: 0x000354E5 File Offset: 0x000336E5
	public ListUserDataMetadataResponse() : this(MothershipApiPINVOKE.new_ListUserDataMetadataResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000340 RID: 832
	private HandleRef swigCPtr;
}
