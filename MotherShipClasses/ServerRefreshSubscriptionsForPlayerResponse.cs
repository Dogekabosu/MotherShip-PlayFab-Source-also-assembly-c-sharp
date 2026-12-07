using System;
using System.Runtime.InteropServices;

// Token: 0x02000228 RID: 552
public class ServerRefreshSubscriptionsForPlayerResponse : MothershipResponse
{
	// Token: 0x06003A4D RID: 14925 RVA: 0x0005836C File Offset: 0x0005656C
	internal ServerRefreshSubscriptionsForPlayerResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerRefreshSubscriptionsForPlayerResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003A4E RID: 14926 RVA: 0x00058388 File Offset: 0x00056588
	internal static HandleRef getCPtr(ServerRefreshSubscriptionsForPlayerResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003A4F RID: 14927 RVA: 0x0005839F File Offset: 0x0005659F
	internal static HandleRef swigRelease(ServerRefreshSubscriptionsForPlayerResponse obj)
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

	// Token: 0x06003A50 RID: 14928 RVA: 0x000583D8 File Offset: 0x000565D8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerRefreshSubscriptionsForPlayerResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170004EA RID: 1258
	// (get) Token: 0x06003A52 RID: 14930 RVA: 0x00058478 File Offset: 0x00056678
	// (set) Token: 0x06003A51 RID: 14929 RVA: 0x00058458 File Offset: 0x00056658
	public SubscriptionsVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ServerRefreshSubscriptionsForPlayerResponse_Results_get(this.swigCPtr);
			SubscriptionsVector result = (intPtr == IntPtr.Zero) ? null : new SubscriptionsVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerRefreshSubscriptionsForPlayerResponse_Results_set(this.swigCPtr, SubscriptionsVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003A53 RID: 14931 RVA: 0x000584B5 File Offset: 0x000566B5
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ServerRefreshSubscriptionsForPlayerResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003A54 RID: 14932 RVA: 0x000584D0 File Offset: 0x000566D0
	public static ServerRefreshSubscriptionsForPlayerResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ServerRefreshSubscriptionsForPlayerResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ServerRefreshSubscriptionsForPlayerResponse result = (intPtr == IntPtr.Zero) ? null : new ServerRefreshSubscriptionsForPlayerResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003A55 RID: 14933 RVA: 0x0005850D File Offset: 0x0005670D
	public ServerRefreshSubscriptionsForPlayerResponse() : this(MothershipApiPINVOKE.new_ServerRefreshSubscriptionsForPlayerResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004F1 RID: 1265
	private HandleRef swigCPtr;
}
