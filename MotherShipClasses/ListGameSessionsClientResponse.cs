using System;
using System.Runtime.InteropServices;

// Token: 0x02000136 RID: 310
public class ListGameSessionsClientResponse : MothershipResponse
{
	// Token: 0x06000EDD RID: 3805 RVA: 0x0002E3C2 File Offset: 0x0002C5C2
	internal ListGameSessionsClientResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListGameSessionsClientResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000EDE RID: 3806 RVA: 0x0002E3DE File Offset: 0x0002C5DE
	internal static HandleRef getCPtr(ListGameSessionsClientResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000EDF RID: 3807 RVA: 0x0002E3F5 File Offset: 0x0002C5F5
	internal static HandleRef swigRelease(ListGameSessionsClientResponse obj)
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

	// Token: 0x06000EE0 RID: 3808 RVA: 0x0002E42C File Offset: 0x0002C62C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListGameSessionsClientResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000EE1 RID: 3809 RVA: 0x0002E4AC File Offset: 0x0002C6AC
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListGameSessionsClientResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000EE2 RID: 3810 RVA: 0x0002E4C8 File Offset: 0x0002C6C8
	public static ListGameSessionsClientResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListGameSessionsClientResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListGameSessionsClientResponse result = (intPtr == IntPtr.Zero) ? null : new ListGameSessionsClientResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700021B RID: 539
	// (get) Token: 0x06000EE4 RID: 3812 RVA: 0x0002E528 File Offset: 0x0002C728
	// (set) Token: 0x06000EE3 RID: 3811 RVA: 0x0002E505 File Offset: 0x0002C705
	public JoinableGameSessionVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListGameSessionsClientResponse_Results_get(this.swigCPtr);
			JoinableGameSessionVector result = (intPtr == IntPtr.Zero) ? null : new JoinableGameSessionVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsClientResponse_Results_set(this.swigCPtr, JoinableGameSessionVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000EE5 RID: 3813 RVA: 0x0002E565 File Offset: 0x0002C765
	public ListGameSessionsClientResponse() : this(MothershipApiPINVOKE.new_ListGameSessionsClientResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002CC RID: 716
	private HandleRef swigCPtr;
}
