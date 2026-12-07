using System;
using System.Runtime.InteropServices;

// Token: 0x020002C3 RID: 707
public class UserHydratedProgressionTreeResponse : MothershipResponse
{
	// Token: 0x06004340 RID: 17216 RVA: 0x00070543 File Offset: 0x0006E743
	internal UserHydratedProgressionTreeResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UserHydratedProgressionTreeResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004341 RID: 17217 RVA: 0x0007055F File Offset: 0x0006E75F
	internal static HandleRef getCPtr(UserHydratedProgressionTreeResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004342 RID: 17218 RVA: 0x00070576 File Offset: 0x0006E776
	internal static HandleRef swigRelease(UserHydratedProgressionTreeResponse obj)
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

	// Token: 0x06004343 RID: 17219 RVA: 0x000705B0 File Offset: 0x0006E7B0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UserHydratedProgressionTreeResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004344 RID: 17220 RVA: 0x00070630 File Offset: 0x0006E830
	public static UserHydratedProgressionTreeResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UserHydratedProgressionTreeResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		UserHydratedProgressionTreeResponse result = (intPtr == IntPtr.Zero) ? null : new UserHydratedProgressionTreeResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000659 RID: 1625
	// (get) Token: 0x06004346 RID: 17222 RVA: 0x00070690 File Offset: 0x0006E890
	// (set) Token: 0x06004345 RID: 17221 RVA: 0x0007066D File Offset: 0x0006E86D
	public ProgressionTree Tree
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UserHydratedProgressionTreeResponse_Tree_get(this.swigCPtr);
			ProgressionTree result = (intPtr == IntPtr.Zero) ? null : new ProgressionTree(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UserHydratedProgressionTreeResponse_Tree_set(this.swigCPtr, ProgressionTree.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700065A RID: 1626
	// (get) Token: 0x06004348 RID: 17224 RVA: 0x000706F0 File Offset: 0x0006E8F0
	// (set) Token: 0x06004347 RID: 17223 RVA: 0x000706CD File Offset: 0x0006E8CD
	public UserHydratedNodeVector Nodes
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UserHydratedProgressionTreeResponse_Nodes_get(this.swigCPtr);
			UserHydratedNodeVector result = (intPtr == IntPtr.Zero) ? null : new UserHydratedNodeVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UserHydratedProgressionTreeResponse_Nodes_set(this.swigCPtr, UserHydratedNodeVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700065B RID: 1627
	// (get) Token: 0x0600434A RID: 17226 RVA: 0x00070750 File Offset: 0x0006E950
	// (set) Token: 0x06004349 RID: 17225 RVA: 0x0007072D File Offset: 0x0006E92D
	public UserHydratedProgressionTrackResponse Track
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UserHydratedProgressionTreeResponse_Track_get(this.swigCPtr);
			UserHydratedProgressionTrackResponse result = (intPtr == IntPtr.Zero) ? null : new UserHydratedProgressionTrackResponse(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UserHydratedProgressionTreeResponse_Track_set(this.swigCPtr, UserHydratedProgressionTrackResponse.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700065C RID: 1628
	// (get) Token: 0x0600434C RID: 17228 RVA: 0x000707A8 File Offset: 0x0006E9A8
	// (set) Token: 0x0600434B RID: 17227 RVA: 0x0007078D File Offset: 0x0006E98D
	public string PlayerId
	{
		get
		{
			string result = MothershipApiPINVOKE.UserHydratedProgressionTreeResponse_PlayerId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UserHydratedProgressionTreeResponse_PlayerId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700065D RID: 1629
	// (get) Token: 0x0600434E RID: 17230 RVA: 0x000707DD File Offset: 0x0006E9DD
	// (set) Token: 0x0600434D RID: 17229 RVA: 0x000707C2 File Offset: 0x0006E9C2
	public bool InventoryRefreshRequired
	{
		get
		{
			bool result = MothershipApiPINVOKE.UserHydratedProgressionTreeResponse_InventoryRefreshRequired_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UserHydratedProgressionTreeResponse_InventoryRefreshRequired_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600434F RID: 17231 RVA: 0x000707F7 File Offset: 0x0006E9F7
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.UserHydratedProgressionTreeResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004350 RID: 17232 RVA: 0x00070812 File Offset: 0x0006EA12
	public UserHydratedProgressionTreeResponse() : this(MothershipApiPINVOKE.new_UserHydratedProgressionTreeResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000613 RID: 1555
	private HandleRef swigCPtr;
}
