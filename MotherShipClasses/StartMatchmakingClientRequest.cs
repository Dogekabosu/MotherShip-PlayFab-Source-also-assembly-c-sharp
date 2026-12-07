using System;
using System.Runtime.InteropServices;

// Token: 0x02000241 RID: 577
public class StartMatchmakingClientRequest : MothershipRequest
{
	// Token: 0x06003B8D RID: 15245 RVA: 0x0005BC88 File Offset: 0x00059E88
	internal StartMatchmakingClientRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.StartMatchmakingClientRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003B8E RID: 15246 RVA: 0x0005BCA4 File Offset: 0x00059EA4
	internal static HandleRef getCPtr(StartMatchmakingClientRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003B8F RID: 15247 RVA: 0x0005BCBB File Offset: 0x00059EBB
	internal static HandleRef swigRelease(StartMatchmakingClientRequest obj)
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

	// Token: 0x06003B90 RID: 15248 RVA: 0x0005BCF4 File Offset: 0x00059EF4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StartMatchmakingClientRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000524 RID: 1316
	// (get) Token: 0x06003B92 RID: 15250 RVA: 0x0005BD8F File Offset: 0x00059F8F
	// (set) Token: 0x06003B91 RID: 15249 RVA: 0x0005BD74 File Offset: 0x00059F74
	public string gamemode
	{
		get
		{
			string result = MothershipApiPINVOKE.StartMatchmakingClientRequest_gamemode_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.StartMatchmakingClientRequest_gamemode_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000525 RID: 1317
	// (get) Token: 0x06003B94 RID: 15252 RVA: 0x0005BDCC File Offset: 0x00059FCC
	// (set) Token: 0x06003B93 RID: 15251 RVA: 0x0005BDA9 File Offset: 0x00059FA9
	public MatchmakingPlayerVector players
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.StartMatchmakingClientRequest_players_get(this.swigCPtr);
			MatchmakingPlayerVector result = (intPtr == IntPtr.Zero) ? null : new MatchmakingPlayerVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.StartMatchmakingClientRequest_players_set(this.swigCPtr, MatchmakingPlayerVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003B95 RID: 15253 RVA: 0x0005BE09 File Offset: 0x0005A009
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.StartMatchmakingClientRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003B96 RID: 15254 RVA: 0x0005BE29 File Offset: 0x0005A029
	public StartMatchmakingClientRequest() : this(MothershipApiPINVOKE.new_StartMatchmakingClientRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000524 RID: 1316
	private HandleRef swigCPtr;
}
