using System;
using System.Runtime.InteropServices;

// Token: 0x020000D3 RID: 211
public class GetPlayerAccountLinksResponse : MothershipResponse
{
	// Token: 0x060009A6 RID: 2470 RVA: 0x0001F12E File Offset: 0x0001D32E
	internal GetPlayerAccountLinksResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetPlayerAccountLinksResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060009A7 RID: 2471 RVA: 0x0001F14A File Offset: 0x0001D34A
	internal static HandleRef getCPtr(GetPlayerAccountLinksResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060009A8 RID: 2472 RVA: 0x0001F161 File Offset: 0x0001D361
	internal static HandleRef swigRelease(GetPlayerAccountLinksResponse obj)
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

	// Token: 0x060009A9 RID: 2473 RVA: 0x0001F198 File Offset: 0x0001D398
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetPlayerAccountLinksResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060009AA RID: 2474 RVA: 0x0001F218 File Offset: 0x0001D418
	public override bool ParseFromResponseString(string response)
	{
		bool playerAccountLinksResponse_ParseFromResponseString = MothershipApiPINVOKE.GetPlayerAccountLinksResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return playerAccountLinksResponse_ParseFromResponseString;
	}

	// Token: 0x060009AB RID: 2475 RVA: 0x0001F234 File Offset: 0x0001D434
	public static GetPlayerAccountLinksResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr playerAccountLinksResponse_FromMothershipResponse = MothershipApiPINVOKE.GetPlayerAccountLinksResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		GetPlayerAccountLinksResponse result = (playerAccountLinksResponse_FromMothershipResponse == IntPtr.Zero) ? null : new GetPlayerAccountLinksResponse(playerAccountLinksResponse_FromMothershipResponse, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000162 RID: 354
	// (get) Token: 0x060009AD RID: 2477 RVA: 0x0001F294 File Offset: 0x0001D494
	// (set) Token: 0x060009AC RID: 2476 RVA: 0x0001F271 File Offset: 0x0001D471
	public PlayerIdentityVector Identities
	{
		get
		{
			IntPtr playerAccountLinksResponse_Identities_get = MothershipApiPINVOKE.GetPlayerAccountLinksResponse_Identities_get(this.swigCPtr);
			PlayerIdentityVector result = (playerAccountLinksResponse_Identities_get == IntPtr.Zero) ? null : new PlayerIdentityVector(playerAccountLinksResponse_Identities_get, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GetPlayerAccountLinksResponse_Identities_set(this.swigCPtr, PlayerIdentityVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060009AE RID: 2478 RVA: 0x0001F2D1 File Offset: 0x0001D4D1
	public GetPlayerAccountLinksResponse() : this(MothershipApiPINVOKE.new_GetPlayerAccountLinksResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001F5 RID: 501
	private HandleRef swigCPtr;

	// Token: 0x040001F6 RID: 502
	public static readonly string identities_name = MothershipApiPINVOKE.GetPlayerAccountLinksResponse_identities_name_get();
}
