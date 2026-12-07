using System;
using System.Runtime.InteropServices;

// Token: 0x02000065 RID: 101
public class CreateServerKeyResponse : MothershipResponse
{
	// Token: 0x0600052D RID: 1325 RVA: 0x00011082 File Offset: 0x0000F282
	internal CreateServerKeyResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateServerKeyResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600052E RID: 1326 RVA: 0x0001109E File Offset: 0x0000F29E
	internal static HandleRef getCPtr(CreateServerKeyResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600052F RID: 1327 RVA: 0x000110B5 File Offset: 0x0000F2B5
	internal static HandleRef swigRelease(CreateServerKeyResponse obj)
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

	// Token: 0x06000530 RID: 1328 RVA: 0x000110EC File Offset: 0x0000F2EC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateServerKeyResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000531 RID: 1329 RVA: 0x0001116C File Offset: 0x0000F36C
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.CreateServerKeyResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000532 RID: 1330 RVA: 0x00011188 File Offset: 0x0000F388
	public static CreateServerKeyResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.CreateServerKeyResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		CreateServerKeyResponse result = (intPtr == IntPtr.Zero) ? null : new CreateServerKeyResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000CD RID: 205
	// (get) Token: 0x06000534 RID: 1332 RVA: 0x000111E8 File Offset: 0x0000F3E8
	// (set) Token: 0x06000533 RID: 1331 RVA: 0x000111C5 File Offset: 0x0000F3C5
	public MothershipServerKey serverKey
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.CreateServerKeyResponse_serverKey_get(this.swigCPtr);
			MothershipServerKey result = (intPtr == IntPtr.Zero) ? null : new MothershipServerKey(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateServerKeyResponse_serverKey_set(this.swigCPtr, MothershipServerKey.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000535 RID: 1333 RVA: 0x00011225 File Offset: 0x0000F425
	public CreateServerKeyResponse() : this(MothershipApiPINVOKE.new_CreateServerKeyResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000101 RID: 257
	private HandleRef swigCPtr;
}
