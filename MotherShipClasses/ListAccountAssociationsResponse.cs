using System;
using System.Runtime.InteropServices;

// Token: 0x0200011C RID: 284
public class ListAccountAssociationsResponse : MothershipResponse
{
	// Token: 0x06000D56 RID: 3414 RVA: 0x00029FFA File Offset: 0x000281FA
	internal ListAccountAssociationsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListAccountAssociationsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000D57 RID: 3415 RVA: 0x0002A016 File Offset: 0x00028216
	internal static HandleRef getCPtr(ListAccountAssociationsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000D58 RID: 3416 RVA: 0x0002A02D File Offset: 0x0002822D
	internal static HandleRef swigRelease(ListAccountAssociationsResponse obj)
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

	// Token: 0x06000D59 RID: 3417 RVA: 0x0002A064 File Offset: 0x00028264
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListAccountAssociationsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000D5A RID: 3418 RVA: 0x0002A0E4 File Offset: 0x000282E4
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListAccountAssociationsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000D5B RID: 3419 RVA: 0x0002A100 File Offset: 0x00028300
	public static ListAccountAssociationsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListAccountAssociationsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListAccountAssociationsResponse result = (intPtr == IntPtr.Zero) ? null : new ListAccountAssociationsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170001E0 RID: 480
	// (get) Token: 0x06000D5D RID: 3421 RVA: 0x0002A160 File Offset: 0x00028360
	// (set) Token: 0x06000D5C RID: 3420 RVA: 0x0002A13D File Offset: 0x0002833D
	public AccountAssociationVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListAccountAssociationsResponse_Results_get(this.swigCPtr);
			AccountAssociationVector result = (intPtr == IntPtr.Zero) ? null : new AccountAssociationVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListAccountAssociationsResponse_Results_set(this.swigCPtr, AccountAssociationVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000D5E RID: 3422 RVA: 0x0002A19D File Offset: 0x0002839D
	public ListAccountAssociationsResponse() : this(MothershipApiPINVOKE.new_ListAccountAssociationsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400029D RID: 669
	private HandleRef swigCPtr;
}
