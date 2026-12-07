using System;
using System.Runtime.InteropServices;

// Token: 0x02000039 RID: 57
public class CreateAccountAssociationResponse : MothershipResponse
{
	// Token: 0x06000319 RID: 793 RVA: 0x0000AE54 File Offset: 0x00009054
	internal CreateAccountAssociationResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateAccountAssociationResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600031A RID: 794 RVA: 0x0000AE70 File Offset: 0x00009070
	internal static HandleRef getCPtr(CreateAccountAssociationResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600031B RID: 795 RVA: 0x0000AE87 File Offset: 0x00009087
	internal static HandleRef swigRelease(CreateAccountAssociationResponse obj)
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

	// Token: 0x0600031C RID: 796 RVA: 0x0000AEC0 File Offset: 0x000090C0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateAccountAssociationResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600031D RID: 797 RVA: 0x0000AF40 File Offset: 0x00009140
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.CreateAccountAssociationResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000068 RID: 104
	// (get) Token: 0x0600031F RID: 799 RVA: 0x0000AF7C File Offset: 0x0000917C
	// (set) Token: 0x0600031E RID: 798 RVA: 0x0000AF5B File Offset: 0x0000915B
	public AccountAssociationVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.CreateAccountAssociationResponse_Results_get(this.swigCPtr);
			AccountAssociationVector result = (intPtr == IntPtr.Zero) ? null : new AccountAssociationVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateAccountAssociationResponse_Results_set(this.swigCPtr, AccountAssociationVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000320 RID: 800 RVA: 0x0000AFBC File Offset: 0x000091BC
	public static CreateAccountAssociationResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.CreateAccountAssociationResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		CreateAccountAssociationResponse result = (intPtr == IntPtr.Zero) ? null : new CreateAccountAssociationResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000321 RID: 801 RVA: 0x0000AFF9 File Offset: 0x000091F9
	public CreateAccountAssociationResponse() : this(MothershipApiPINVOKE.new_CreateAccountAssociationResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000086 RID: 134
	private HandleRef swigCPtr;
}
