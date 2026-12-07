using System;
using System.Runtime.InteropServices;

// Token: 0x02000201 RID: 513
public class RegisterGameSessionServerResponse : MothershipResponse
{
	// Token: 0x060038D2 RID: 14546 RVA: 0x00053660 File Offset: 0x00051860
	internal RegisterGameSessionServerResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RegisterGameSessionServerResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060038D3 RID: 14547 RVA: 0x0005367C File Offset: 0x0005187C
	internal static HandleRef getCPtr(RegisterGameSessionServerResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060038D4 RID: 14548 RVA: 0x00053693 File Offset: 0x00051893
	internal static HandleRef swigRelease(RegisterGameSessionServerResponse obj)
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

	// Token: 0x060038D5 RID: 14549 RVA: 0x000536CC File Offset: 0x000518CC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RegisterGameSessionServerResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060038D6 RID: 14550 RVA: 0x0005374C File Offset: 0x0005194C
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.RegisterGameSessionServerResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060038D7 RID: 14551 RVA: 0x00053768 File Offset: 0x00051968
	public static RegisterGameSessionServerResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.RegisterGameSessionServerResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		RegisterGameSessionServerResponse result = (intPtr == IntPtr.Zero) ? null : new RegisterGameSessionServerResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170004BE RID: 1214
	// (get) Token: 0x060038D9 RID: 14553 RVA: 0x000537C8 File Offset: 0x000519C8
	// (set) Token: 0x060038D8 RID: 14552 RVA: 0x000537A5 File Offset: 0x000519A5
	public GameSession Result
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.RegisterGameSessionServerResponse_Result_get(this.swigCPtr);
			GameSession result = (intPtr == IntPtr.Zero) ? null : new GameSession(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionServerResponse_Result_set(this.swigCPtr, GameSession.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060038DA RID: 14554 RVA: 0x00053805 File Offset: 0x00051A05
	public RegisterGameSessionServerResponse() : this(MothershipApiPINVOKE.new_RegisterGameSessionServerResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400049F RID: 1183
	private HandleRef swigCPtr;
}
