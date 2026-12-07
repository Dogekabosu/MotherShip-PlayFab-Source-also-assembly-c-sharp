using System;
using System.Runtime.InteropServices;

// Token: 0x02000127 RID: 295
public class ListDeploymentsResponse : MothershipResponse
{
	// Token: 0x06000DC5 RID: 3525 RVA: 0x0002B669 File Offset: 0x00029869
	internal ListDeploymentsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListDeploymentsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000DC6 RID: 3526 RVA: 0x0002B685 File Offset: 0x00029885
	internal static HandleRef getCPtr(ListDeploymentsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000DC7 RID: 3527 RVA: 0x0002B69C File Offset: 0x0002989C
	internal static HandleRef swigRelease(ListDeploymentsResponse obj)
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

	// Token: 0x06000DC8 RID: 3528 RVA: 0x0002B6D4 File Offset: 0x000298D4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListDeploymentsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000DC9 RID: 3529 RVA: 0x0002B754 File Offset: 0x00029954
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListDeploymentsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000DCA RID: 3530 RVA: 0x0002B770 File Offset: 0x00029970
	public static ListDeploymentsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListDeploymentsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListDeploymentsResponse result = (intPtr == IntPtr.Zero) ? null : new ListDeploymentsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170001EF RID: 495
	// (get) Token: 0x06000DCC RID: 3532 RVA: 0x0002B7D0 File Offset: 0x000299D0
	// (set) Token: 0x06000DCB RID: 3531 RVA: 0x0002B7AD File Offset: 0x000299AD
	public ListDeploymentsResultVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListDeploymentsResponse_Results_get(this.swigCPtr);
			ListDeploymentsResultVector result = (intPtr == IntPtr.Zero) ? null : new ListDeploymentsResultVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListDeploymentsResponse_Results_set(this.swigCPtr, ListDeploymentsResultVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000DCD RID: 3533 RVA: 0x0002B80D File Offset: 0x00029A0D
	public ListDeploymentsResponse() : this(MothershipApiPINVOKE.new_ListDeploymentsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002B4 RID: 692
	private HandleRef swigCPtr;
}
