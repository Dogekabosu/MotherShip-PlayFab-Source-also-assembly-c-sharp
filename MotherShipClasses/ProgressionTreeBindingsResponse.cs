using System;
using System.Runtime.InteropServices;

// Token: 0x020001F3 RID: 499
public class ProgressionTreeBindingsResponse : MothershipResponse
{
	// Token: 0x060037C0 RID: 14272 RVA: 0x00050945 File Offset: 0x0004EB45
	internal ProgressionTreeBindingsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ProgressionTreeBindingsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060037C1 RID: 14273 RVA: 0x00050961 File Offset: 0x0004EB61
	internal static HandleRef getCPtr(ProgressionTreeBindingsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060037C2 RID: 14274 RVA: 0x00050978 File Offset: 0x0004EB78
	internal static HandleRef swigRelease(ProgressionTreeBindingsResponse obj)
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

	// Token: 0x060037C3 RID: 14275 RVA: 0x000509B0 File Offset: 0x0004EBB0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ProgressionTreeBindingsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060037C4 RID: 14276 RVA: 0x00050A30 File Offset: 0x0004EC30
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ProgressionTreeBindingsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060037C5 RID: 14277 RVA: 0x00050A4C File Offset: 0x0004EC4C
	public static ProgressionTreeBindingsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ProgressionTreeBindingsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ProgressionTreeBindingsResponse result = (intPtr == IntPtr.Zero) ? null : new ProgressionTreeBindingsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700048F RID: 1167
	// (get) Token: 0x060037C7 RID: 14279 RVA: 0x00050AAC File Offset: 0x0004ECAC
	// (set) Token: 0x060037C6 RID: 14278 RVA: 0x00050A89 File Offset: 0x0004EC89
	public ProgressionTreeBindingVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ProgressionTreeBindingsResponse_Results_get(this.swigCPtr);
			ProgressionTreeBindingVector result = (intPtr == IntPtr.Zero) ? null : new ProgressionTreeBindingVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTreeBindingsResponse_Results_set(this.swigCPtr, ProgressionTreeBindingVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060037C8 RID: 14280 RVA: 0x00050AE9 File Offset: 0x0004ECE9
	public ProgressionTreeBindingsResponse() : this(MothershipApiPINVOKE.new_ProgressionTreeBindingsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000480 RID: 1152
	private HandleRef swigCPtr;

	// Token: 0x04000481 RID: 1153
	public static readonly string Results_name = MothershipApiPINVOKE.ProgressionTreeBindingsResponse_Results_name_get();
}
