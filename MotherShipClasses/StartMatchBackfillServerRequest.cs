using System;
using System.Runtime.InteropServices;

// Token: 0x0200023F RID: 575
public class StartMatchBackfillServerRequest : MothershipRequest
{
	// Token: 0x06003B78 RID: 15224 RVA: 0x0005B8D7 File Offset: 0x00059AD7
	internal StartMatchBackfillServerRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.StartMatchBackfillServerRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003B79 RID: 15225 RVA: 0x0005B8F3 File Offset: 0x00059AF3
	internal static HandleRef getCPtr(StartMatchBackfillServerRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003B7A RID: 15226 RVA: 0x0005B90A File Offset: 0x00059B0A
	internal static HandleRef swigRelease(StartMatchBackfillServerRequest obj)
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

	// Token: 0x06003B7B RID: 15227 RVA: 0x0005B944 File Offset: 0x00059B44
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StartMatchBackfillServerRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000520 RID: 1312
	// (get) Token: 0x06003B7D RID: 15229 RVA: 0x0005B9DF File Offset: 0x00059BDF
	// (set) Token: 0x06003B7C RID: 15228 RVA: 0x0005B9C4 File Offset: 0x00059BC4
	public string ticket_id
	{
		get
		{
			string result = MothershipApiPINVOKE.StartMatchBackfillServerRequest_ticket_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.StartMatchBackfillServerRequest_ticket_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000521 RID: 1313
	// (get) Token: 0x06003B7F RID: 15231 RVA: 0x0005BA14 File Offset: 0x00059C14
	// (set) Token: 0x06003B7E RID: 15230 RVA: 0x0005B9F9 File Offset: 0x00059BF9
	public string gamemode
	{
		get
		{
			string result = MothershipApiPINVOKE.StartMatchBackfillServerRequest_gamemode_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.StartMatchBackfillServerRequest_gamemode_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000522 RID: 1314
	// (get) Token: 0x06003B81 RID: 15233 RVA: 0x0005BA50 File Offset: 0x00059C50
	// (set) Token: 0x06003B80 RID: 15232 RVA: 0x0005BA2E File Offset: 0x00059C2E
	public MatchmakingPlayerVector players
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.StartMatchBackfillServerRequest_players_get(this.swigCPtr);
			MatchmakingPlayerVector result = (intPtr == IntPtr.Zero) ? null : new MatchmakingPlayerVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.StartMatchBackfillServerRequest_players_set(this.swigCPtr, MatchmakingPlayerVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003B82 RID: 15234 RVA: 0x0005BA8D File Offset: 0x00059C8D
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.StartMatchBackfillServerRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003B83 RID: 15235 RVA: 0x0005BAAD File Offset: 0x00059CAD
	public StartMatchBackfillServerRequest() : this(MothershipApiPINVOKE.new_StartMatchBackfillServerRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000522 RID: 1314
	private HandleRef swigCPtr;
}
