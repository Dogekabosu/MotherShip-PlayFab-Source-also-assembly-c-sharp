using System;
using System.Runtime.InteropServices;

// Token: 0x020002BF RID: 703
public class UserHydratedNodeDefinition : TreeNodeDefinition
{
	// Token: 0x060042BA RID: 17082 RVA: 0x0006F123 File Offset: 0x0006D323
	internal UserHydratedNodeDefinition(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UserHydratedNodeDefinition_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060042BB RID: 17083 RVA: 0x0006F13F File Offset: 0x0006D33F
	internal static HandleRef getCPtr(UserHydratedNodeDefinition obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060042BC RID: 17084 RVA: 0x0006F156 File Offset: 0x0006D356
	internal static HandleRef swigRelease(UserHydratedNodeDefinition obj)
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

	// Token: 0x060042BD RID: 17085 RVA: 0x0006F190 File Offset: 0x0006D390
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UserHydratedNodeDefinition(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060042BE RID: 17086 RVA: 0x0006F210 File Offset: 0x0006D410
	public new static TreeNodeDefinition FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UserHydratedNodeDefinition_FromMothershipResponse(MothershipResponse.getCPtr(response));
		TreeNodeDefinition result = (intPtr == IntPtr.Zero) ? null : new TreeNodeDefinition(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000641 RID: 1601
	// (get) Token: 0x060042C0 RID: 17088 RVA: 0x0006F268 File Offset: 0x0006D468
	// (set) Token: 0x060042BF RID: 17087 RVA: 0x0006F24D File Offset: 0x0006D44D
	public bool unlocked
	{
		get
		{
			bool result = MothershipApiPINVOKE.UserHydratedNodeDefinition_unlocked_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UserHydratedNodeDefinition_unlocked_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060042C1 RID: 17089 RVA: 0x0006F282 File Offset: 0x0006D482
	public new bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.UserHydratedNodeDefinition_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060042C2 RID: 17090 RVA: 0x0006F29D File Offset: 0x0006D49D
	public UserHydratedNodeDefinition() : this(MothershipApiPINVOKE.new_UserHydratedNodeDefinition(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400060D RID: 1549
	private HandleRef swigCPtr;
}
