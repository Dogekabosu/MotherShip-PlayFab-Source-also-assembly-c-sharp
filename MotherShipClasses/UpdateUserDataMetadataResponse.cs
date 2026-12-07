using System;
using System.Runtime.InteropServices;

// Token: 0x020002BC RID: 700
public class UpdateUserDataMetadataResponse : MothershipResponse
{
	// Token: 0x0600424B RID: 16971 RVA: 0x0006E08D File Offset: 0x0006C28D
	internal UpdateUserDataMetadataResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateUserDataMetadataResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600424C RID: 16972 RVA: 0x0006E0A9 File Offset: 0x0006C2A9
	internal static HandleRef getCPtr(UpdateUserDataMetadataResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600424D RID: 16973 RVA: 0x0006E0C0 File Offset: 0x0006C2C0
	internal static HandleRef swigRelease(UpdateUserDataMetadataResponse obj)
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

	// Token: 0x0600424E RID: 16974 RVA: 0x0006E0F8 File Offset: 0x0006C2F8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateUserDataMetadataResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600424F RID: 16975 RVA: 0x0006E178 File Offset: 0x0006C378
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.UpdateUserDataMetadataResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004250 RID: 16976 RVA: 0x0006E194 File Offset: 0x0006C394
	public static UpdateUserDataMetadataResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UpdateUserDataMetadataResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		UpdateUserDataMetadataResponse result = (intPtr == IntPtr.Zero) ? null : new UpdateUserDataMetadataResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000631 RID: 1585
	// (get) Token: 0x06004252 RID: 16978 RVA: 0x0006E1EC File Offset: 0x0006C3EC
	// (set) Token: 0x06004251 RID: 16977 RVA: 0x0006E1D1 File Offset: 0x0006C3D1
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateUserDataMetadataResponse_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateUserDataMetadataResponse_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000632 RID: 1586
	// (get) Token: 0x06004254 RID: 16980 RVA: 0x0006E221 File Offset: 0x0006C421
	// (set) Token: 0x06004253 RID: 16979 RVA: 0x0006E206 File Offset: 0x0006C406
	public string keyName
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateUserDataMetadataResponse_keyName_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateUserDataMetadataResponse_keyName_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06004255 RID: 16981 RVA: 0x0006E23B File Offset: 0x0006C43B
	public UpdateUserDataMetadataResponse() : this(MothershipApiPINVOKE.new_UpdateUserDataMetadataResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000608 RID: 1544
	private HandleRef swigCPtr;
}
