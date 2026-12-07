using System;
using System.Runtime.InteropServices;

// Token: 0x020000ED RID: 237
public class GetSingleProgressionTreeBindingResponse : MothershipResponse
{
	// Token: 0x06000AB4 RID: 2740 RVA: 0x00022898 File Offset: 0x00020A98
	internal GetSingleProgressionTreeBindingResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetSingleProgressionTreeBindingResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000AB5 RID: 2741 RVA: 0x000228B4 File Offset: 0x00020AB4
	internal static HandleRef getCPtr(GetSingleProgressionTreeBindingResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000AB6 RID: 2742 RVA: 0x000228CB File Offset: 0x00020ACB
	internal static HandleRef swigRelease(GetSingleProgressionTreeBindingResponse obj)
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

	// Token: 0x06000AB7 RID: 2743 RVA: 0x00022904 File Offset: 0x00020B04
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetSingleProgressionTreeBindingResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000AB8 RID: 2744 RVA: 0x00022984 File Offset: 0x00020B84
	public override bool ParseFromResponseString(string response)
	{
		bool singleProgressionTreeBindingResponse_ParseFromResponseString = MothershipApiPINVOKE.GetSingleProgressionTreeBindingResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return singleProgressionTreeBindingResponse_ParseFromResponseString;
	}

	// Token: 0x06000AB9 RID: 2745 RVA: 0x000229A0 File Offset: 0x00020BA0
	public static GetSingleProgressionTreeBindingResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr singleProgressionTreeBindingResponse_FromMothershipResponse = MothershipApiPINVOKE.GetSingleProgressionTreeBindingResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		GetSingleProgressionTreeBindingResponse result = (singleProgressionTreeBindingResponse_FromMothershipResponse == IntPtr.Zero) ? null : new GetSingleProgressionTreeBindingResponse(singleProgressionTreeBindingResponse_FromMothershipResponse, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000184 RID: 388
	// (get) Token: 0x06000ABB RID: 2747 RVA: 0x00022A00 File Offset: 0x00020C00
	// (set) Token: 0x06000ABA RID: 2746 RVA: 0x000229DD File Offset: 0x00020BDD
	public ProgressionTreeBindingResponse Results
	{
		get
		{
			IntPtr singleProgressionTreeBindingResponse_Results_get = MothershipApiPINVOKE.GetSingleProgressionTreeBindingResponse_Results_get(this.swigCPtr);
			ProgressionTreeBindingResponse result = (singleProgressionTreeBindingResponse_Results_get == IntPtr.Zero) ? null : new ProgressionTreeBindingResponse(singleProgressionTreeBindingResponse_Results_get, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GetSingleProgressionTreeBindingResponse_Results_set(this.swigCPtr, ProgressionTreeBindingResponse.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000ABC RID: 2748 RVA: 0x00022A3D File Offset: 0x00020C3D
	public GetSingleProgressionTreeBindingResponse() : this(MothershipApiPINVOKE.new_GetSingleProgressionTreeBindingResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000235 RID: 565
	private HandleRef swigCPtr;

	// Token: 0x04000236 RID: 566
	public static readonly string Results_name = MothershipApiPINVOKE.GetSingleProgressionTreeBindingResponse_Results_name_get();
}
