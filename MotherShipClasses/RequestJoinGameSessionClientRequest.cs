using System;
using System.Runtime.InteropServices;

// Token: 0x02000207 RID: 519
public class RequestJoinGameSessionClientRequest : MothershipRequest
{
	// Token: 0x06003905 RID: 14597 RVA: 0x0005418C File Offset: 0x0005238C
	internal RequestJoinGameSessionClientRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RequestJoinGameSessionClientRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003906 RID: 14598 RVA: 0x000541A8 File Offset: 0x000523A8
	internal static HandleRef getCPtr(RequestJoinGameSessionClientRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003907 RID: 14599 RVA: 0x000541BF File Offset: 0x000523BF
	internal static HandleRef swigRelease(RequestJoinGameSessionClientRequest obj)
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

	// Token: 0x06003908 RID: 14600 RVA: 0x000541F8 File Offset: 0x000523F8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RequestJoinGameSessionClientRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170004C1 RID: 1217
	// (get) Token: 0x0600390A RID: 14602 RVA: 0x00054293 File Offset: 0x00052493
	// (set) Token: 0x06003909 RID: 14601 RVA: 0x00054278 File Offset: 0x00052478
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.RequestJoinGameSessionClientRequest_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RequestJoinGameSessionClientRequest_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600390B RID: 14603 RVA: 0x000542AD File Offset: 0x000524AD
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.RequestJoinGameSessionClientRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600390C RID: 14604 RVA: 0x000542CD File Offset: 0x000524CD
	public RequestJoinGameSessionClientRequest() : this(MothershipApiPINVOKE.new_RequestJoinGameSessionClientRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004AB RID: 1195
	private HandleRef swigCPtr;
}
