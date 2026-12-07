using System;
using System.Runtime.InteropServices;

// Token: 0x02000131 RID: 305
public class ListEnvironmentsResponse : MothershipResponse
{
	// Token: 0x06000E6D RID: 3693 RVA: 0x0002D33C File Offset: 0x0002B53C
	internal ListEnvironmentsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListEnvironmentsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000E6E RID: 3694 RVA: 0x0002D358 File Offset: 0x0002B558
	internal static HandleRef getCPtr(ListEnvironmentsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000E6F RID: 3695 RVA: 0x0002D36F File Offset: 0x0002B56F
	internal static HandleRef swigRelease(ListEnvironmentsResponse obj)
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

	// Token: 0x06000E70 RID: 3696 RVA: 0x0002D3A8 File Offset: 0x0002B5A8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListEnvironmentsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000E71 RID: 3697 RVA: 0x0002D428 File Offset: 0x0002B628
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListEnvironmentsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000E72 RID: 3698 RVA: 0x0002D444 File Offset: 0x0002B644
	public static ListEnvironmentsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListEnvironmentsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListEnvironmentsResponse result = (intPtr == IntPtr.Zero) ? null : new ListEnvironmentsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000202 RID: 514
	// (get) Token: 0x06000E74 RID: 3700 RVA: 0x0002D4A4 File Offset: 0x0002B6A4
	// (set) Token: 0x06000E73 RID: 3699 RVA: 0x0002D481 File Offset: 0x0002B681
	public ListEnvsResultVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListEnvironmentsResponse_Results_get(this.swigCPtr);
			ListEnvsResultVector result = (intPtr == IntPtr.Zero) ? null : new ListEnvsResultVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListEnvironmentsResponse_Results_set(this.swigCPtr, ListEnvsResultVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000E75 RID: 3701 RVA: 0x0002D4E1 File Offset: 0x0002B6E1
	public ListEnvironmentsResponse() : this(MothershipApiPINVOKE.new_ListEnvironmentsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002C6 RID: 710
	private HandleRef swigCPtr;
}
