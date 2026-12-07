using System;
using System.Runtime.InteropServices;

// Token: 0x02000079 RID: 121
public class CreateUserDataMetadataResponse : MothershipResponse
{
	// Token: 0x060005FF RID: 1535 RVA: 0x00013944 File Offset: 0x00011B44
	internal CreateUserDataMetadataResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateUserDataMetadataResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000600 RID: 1536 RVA: 0x00013960 File Offset: 0x00011B60
	internal static HandleRef getCPtr(CreateUserDataMetadataResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000601 RID: 1537 RVA: 0x00013977 File Offset: 0x00011B77
	internal static HandleRef swigRelease(CreateUserDataMetadataResponse obj)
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

	// Token: 0x06000602 RID: 1538 RVA: 0x000139B0 File Offset: 0x00011BB0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateUserDataMetadataResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000603 RID: 1539 RVA: 0x00013A30 File Offset: 0x00011C30
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.CreateUserDataMetadataResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000604 RID: 1540 RVA: 0x00013A4C File Offset: 0x00011C4C
	public static CreateUserDataMetadataResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.CreateUserDataMetadataResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		CreateUserDataMetadataResponse result = (intPtr == IntPtr.Zero) ? null : new CreateUserDataMetadataResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000EC RID: 236
	// (get) Token: 0x06000606 RID: 1542 RVA: 0x00013AA4 File Offset: 0x00011CA4
	// (set) Token: 0x06000605 RID: 1541 RVA: 0x00013A89 File Offset: 0x00011C89
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateUserDataMetadataResponse_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateUserDataMetadataResponse_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000ED RID: 237
	// (get) Token: 0x06000608 RID: 1544 RVA: 0x00013AD9 File Offset: 0x00011CD9
	// (set) Token: 0x06000607 RID: 1543 RVA: 0x00013ABE File Offset: 0x00011CBE
	public string keyName
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateUserDataMetadataResponse_keyName_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateUserDataMetadataResponse_keyName_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000609 RID: 1545 RVA: 0x00013AF3 File Offset: 0x00011CF3
	public CreateUserDataMetadataResponse() : this(MothershipApiPINVOKE.new_CreateUserDataMetadataResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400012A RID: 298
	private HandleRef swigCPtr;
}
