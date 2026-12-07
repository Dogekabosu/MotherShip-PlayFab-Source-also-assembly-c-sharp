using System;
using System.Runtime.InteropServices;

// Token: 0x02000064 RID: 100
public class CreateServerKeyRequest : MothershipRequest
{
	// Token: 0x06000521 RID: 1313 RVA: 0x00010EBB File Offset: 0x0000F0BB
	internal CreateServerKeyRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateServerKeyRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000522 RID: 1314 RVA: 0x00010ED7 File Offset: 0x0000F0D7
	internal static HandleRef getCPtr(CreateServerKeyRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000523 RID: 1315 RVA: 0x00010EEE File Offset: 0x0000F0EE
	internal static HandleRef swigRelease(CreateServerKeyRequest obj)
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

	// Token: 0x06000524 RID: 1316 RVA: 0x00010F28 File Offset: 0x0000F128
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateServerKeyRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000525 RID: 1317 RVA: 0x00010FA8 File Offset: 0x0000F1A8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateServerKeyRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000CA RID: 202
	// (get) Token: 0x06000527 RID: 1319 RVA: 0x00010FE3 File Offset: 0x0000F1E3
	// (set) Token: 0x06000526 RID: 1318 RVA: 0x00010FC8 File Offset: 0x0000F1C8
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateServerKeyRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateServerKeyRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000CB RID: 203
	// (get) Token: 0x06000529 RID: 1321 RVA: 0x00011018 File Offset: 0x0000F218
	// (set) Token: 0x06000528 RID: 1320 RVA: 0x00010FFD File Offset: 0x0000F1FD
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateServerKeyRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateServerKeyRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000CC RID: 204
	// (get) Token: 0x0600052B RID: 1323 RVA: 0x0001104D File Offset: 0x0000F24D
	// (set) Token: 0x0600052A RID: 1322 RVA: 0x00011032 File Offset: 0x0000F232
	public string keyName
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateServerKeyRequest_keyName_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateServerKeyRequest_keyName_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600052C RID: 1324 RVA: 0x00011067 File Offset: 0x0000F267
	public CreateServerKeyRequest() : this(MothershipApiPINVOKE.new_CreateServerKeyRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000100 RID: 256
	private HandleRef swigCPtr;
}
