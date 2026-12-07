using System;
using System.Runtime.InteropServices;

// Token: 0x0200015B RID: 347
public class ListTitlesResponse : MothershipResponse
{
	// Token: 0x0600104C RID: 4172 RVA: 0x00032FF3 File Offset: 0x000311F3
	internal ListTitlesResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListTitlesResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600104D RID: 4173 RVA: 0x0003300F File Offset: 0x0003120F
	internal static HandleRef getCPtr(ListTitlesResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600104E RID: 4174 RVA: 0x00033026 File Offset: 0x00031226
	internal static HandleRef swigRelease(ListTitlesResponse obj)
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

	// Token: 0x0600104F RID: 4175 RVA: 0x00033060 File Offset: 0x00031260
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListTitlesResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06001050 RID: 4176 RVA: 0x000330E0 File Offset: 0x000312E0
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListTitlesResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06001051 RID: 4177 RVA: 0x000330FC File Offset: 0x000312FC
	public static ListTitlesResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListTitlesResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListTitlesResponse result = (intPtr == IntPtr.Zero) ? null : new ListTitlesResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000245 RID: 581
	// (get) Token: 0x06001053 RID: 4179 RVA: 0x0003315C File Offset: 0x0003135C
	// (set) Token: 0x06001052 RID: 4178 RVA: 0x00033139 File Offset: 0x00031339
	public ListTitlesResultVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListTitlesResponse_Results_get(this.swigCPtr);
			ListTitlesResultVector result = (intPtr == IntPtr.Zero) ? null : new ListTitlesResultVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListTitlesResponse_Results_set(this.swigCPtr, ListTitlesResultVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06001054 RID: 4180 RVA: 0x00033199 File Offset: 0x00031399
	public ListTitlesResponse() : this(MothershipApiPINVOKE.new_ListTitlesResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000323 RID: 803
	private HandleRef swigCPtr;
}
