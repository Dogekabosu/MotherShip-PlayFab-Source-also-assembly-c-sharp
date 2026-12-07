using System;
using System.Runtime.InteropServices;

// Token: 0x02000227 RID: 551
public class ServerRefreshSubscriptionsForPlayerRequest : MothershipRequest
{
	// Token: 0x06003A45 RID: 14917 RVA: 0x00058210 File Offset: 0x00056410
	internal ServerRefreshSubscriptionsForPlayerRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerRefreshSubscriptionsForPlayerRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003A46 RID: 14918 RVA: 0x0005822C File Offset: 0x0005642C
	internal static HandleRef getCPtr(ServerRefreshSubscriptionsForPlayerRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003A47 RID: 14919 RVA: 0x00058243 File Offset: 0x00056443
	internal static HandleRef swigRelease(ServerRefreshSubscriptionsForPlayerRequest obj)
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

	// Token: 0x06003A48 RID: 14920 RVA: 0x0005827C File Offset: 0x0005647C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerRefreshSubscriptionsForPlayerRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003A49 RID: 14921 RVA: 0x000582FC File Offset: 0x000564FC
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ServerRefreshSubscriptionsForPlayerRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170004E9 RID: 1257
	// (get) Token: 0x06003A4B RID: 14923 RVA: 0x00058337 File Offset: 0x00056537
	// (set) Token: 0x06003A4A RID: 14922 RVA: 0x0005831C File Offset: 0x0005651C
	public string playerId
	{
		get
		{
			string result = MothershipApiPINVOKE.ServerRefreshSubscriptionsForPlayerRequest_playerId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerRefreshSubscriptionsForPlayerRequest_playerId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003A4C RID: 14924 RVA: 0x00058351 File Offset: 0x00056551
	public ServerRefreshSubscriptionsForPlayerRequest() : this(MothershipApiPINVOKE.new_ServerRefreshSubscriptionsForPlayerRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004F0 RID: 1264
	private HandleRef swigCPtr;
}
