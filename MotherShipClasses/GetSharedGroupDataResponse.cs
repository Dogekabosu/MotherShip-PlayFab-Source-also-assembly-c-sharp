using System;
using System.Runtime.InteropServices;

// Token: 0x020000EB RID: 235
public class GetSharedGroupDataResponse : MothershipResponse
{
	// Token: 0x06000A9F RID: 2719 RVA: 0x000224AC File Offset: 0x000206AC
	internal GetSharedGroupDataResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetSharedGroupDataResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000AA0 RID: 2720 RVA: 0x000224C8 File Offset: 0x000206C8
	internal static HandleRef getCPtr(GetSharedGroupDataResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000AA1 RID: 2721 RVA: 0x000224DF File Offset: 0x000206DF
	internal static HandleRef swigRelease(GetSharedGroupDataResponse obj)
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

	// Token: 0x06000AA2 RID: 2722 RVA: 0x00022518 File Offset: 0x00020718
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetSharedGroupDataResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000AA3 RID: 2723 RVA: 0x00022598 File Offset: 0x00020798
	public override bool ParseFromResponseString(string response)
	{
		bool sharedGroupDataResponse_ParseFromResponseString = MothershipApiPINVOKE.GetSharedGroupDataResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return sharedGroupDataResponse_ParseFromResponseString;
	}

	// Token: 0x06000AA4 RID: 2724 RVA: 0x000225B4 File Offset: 0x000207B4
	public static GetSharedGroupDataResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr sharedGroupDataResponse_FromMothershipResponse = MothershipApiPINVOKE.GetSharedGroupDataResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		GetSharedGroupDataResponse result = (sharedGroupDataResponse_FromMothershipResponse == IntPtr.Zero) ? null : new GetSharedGroupDataResponse(sharedGroupDataResponse_FromMothershipResponse, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000181 RID: 385
	// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x00022614 File Offset: 0x00020814
	// (set) Token: 0x06000AA5 RID: 2725 RVA: 0x000225F1 File Offset: 0x000207F1
	public SharedGroupDataRecordMap data
	{
		get
		{
			IntPtr sharedGroupDataResponse_data_get = MothershipApiPINVOKE.GetSharedGroupDataResponse_data_get(this.swigCPtr);
			SharedGroupDataRecordMap result = (sharedGroupDataResponse_data_get == IntPtr.Zero) ? null : new SharedGroupDataRecordMap(sharedGroupDataResponse_data_get, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GetSharedGroupDataResponse_data_set(this.swigCPtr, SharedGroupDataRecordMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000182 RID: 386
	// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x00022674 File Offset: 0x00020874
	// (set) Token: 0x06000AA7 RID: 2727 RVA: 0x00022651 File Offset: 0x00020851
	public StringVector members
	{
		get
		{
			IntPtr sharedGroupDataResponse_members_get = MothershipApiPINVOKE.GetSharedGroupDataResponse_members_get(this.swigCPtr);
			StringVector result = (sharedGroupDataResponse_members_get == IntPtr.Zero) ? null : new StringVector(sharedGroupDataResponse_members_get, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GetSharedGroupDataResponse_members_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000AA9 RID: 2729 RVA: 0x000226B1 File Offset: 0x000208B1
	public GetSharedGroupDataResponse() : this(MothershipApiPINVOKE.new_GetSharedGroupDataResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000232 RID: 562
	private HandleRef swigCPtr;
}
