using System;
using System.Runtime.InteropServices;

// Token: 0x02000134 RID: 308
public class ListGameSessionsAutomationResponse : MothershipResponse
{
	// Token: 0x06000EC0 RID: 3776 RVA: 0x0002DF68 File Offset: 0x0002C168
	internal ListGameSessionsAutomationResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListGameSessionsAutomationResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000EC1 RID: 3777 RVA: 0x0002DF84 File Offset: 0x0002C184
	internal static HandleRef getCPtr(ListGameSessionsAutomationResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000EC2 RID: 3778 RVA: 0x0002DF9B File Offset: 0x0002C19B
	internal static HandleRef swigRelease(ListGameSessionsAutomationResponse obj)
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

	// Token: 0x06000EC3 RID: 3779 RVA: 0x0002DFD4 File Offset: 0x0002C1D4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListGameSessionsAutomationResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000EC4 RID: 3780 RVA: 0x0002E054 File Offset: 0x0002C254
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListGameSessionsAutomationResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000EC5 RID: 3781 RVA: 0x0002E070 File Offset: 0x0002C270
	public static ListGameSessionsAutomationResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListGameSessionsAutomationResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListGameSessionsAutomationResponse result = (intPtr == IntPtr.Zero) ? null : new ListGameSessionsAutomationResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000213 RID: 531
	// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x0002E0D0 File Offset: 0x0002C2D0
	// (set) Token: 0x06000EC6 RID: 3782 RVA: 0x0002E0AD File Offset: 0x0002C2AD
	public GameSessionVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListGameSessionsAutomationResponse_Results_get(this.swigCPtr);
			GameSessionVector result = (intPtr == IntPtr.Zero) ? null : new GameSessionVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsAutomationResponse_Results_set(this.swigCPtr, GameSessionVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000EC8 RID: 3784 RVA: 0x0002E10D File Offset: 0x0002C30D
	public ListGameSessionsAutomationResponse() : this(MothershipApiPINVOKE.new_ListGameSessionsAutomationResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002CA RID: 714
	private HandleRef swigCPtr;
}
