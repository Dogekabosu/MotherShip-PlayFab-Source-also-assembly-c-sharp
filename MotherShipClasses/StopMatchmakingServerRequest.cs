using System;
using System.Runtime.InteropServices;

// Token: 0x0200024A RID: 586
public class StopMatchmakingServerRequest : MothershipRequest
{
	// Token: 0x06003BD8 RID: 15320 RVA: 0x0005CCDB File Offset: 0x0005AEDB
	internal StopMatchmakingServerRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.StopMatchmakingServerRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003BD9 RID: 15321 RVA: 0x0005CCF7 File Offset: 0x0005AEF7
	internal static HandleRef getCPtr(StopMatchmakingServerRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003BDA RID: 15322 RVA: 0x0005CD0E File Offset: 0x0005AF0E
	internal static HandleRef swigRelease(StopMatchmakingServerRequest obj)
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

	// Token: 0x06003BDB RID: 15323 RVA: 0x0005CD48 File Offset: 0x0005AF48
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StopMatchmakingServerRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000528 RID: 1320
	// (get) Token: 0x06003BDD RID: 15325 RVA: 0x0005CDE3 File Offset: 0x0005AFE3
	// (set) Token: 0x06003BDC RID: 15324 RVA: 0x0005CDC8 File Offset: 0x0005AFC8
	public string ticket_id
	{
		get
		{
			string result = MothershipApiPINVOKE.StopMatchmakingServerRequest_ticket_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.StopMatchmakingServerRequest_ticket_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003BDE RID: 15326 RVA: 0x0005CDFD File Offset: 0x0005AFFD
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.StopMatchmakingServerRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003BDF RID: 15327 RVA: 0x0005CE1D File Offset: 0x0005B01D
	public StopMatchmakingServerRequest() : this(MothershipApiPINVOKE.new_StopMatchmakingServerRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000536 RID: 1334
	private HandleRef swigCPtr;
}
