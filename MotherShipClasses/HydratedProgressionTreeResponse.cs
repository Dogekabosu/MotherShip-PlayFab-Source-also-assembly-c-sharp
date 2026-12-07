using System;
using System.Runtime.InteropServices;

// Token: 0x02000108 RID: 264
public class HydratedProgressionTreeResponse : MothershipResponse
{
	// Token: 0x06000BF8 RID: 3064 RVA: 0x00026780 File Offset: 0x00024980
	internal HydratedProgressionTreeResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.HydratedProgressionTreeResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000BF9 RID: 3065 RVA: 0x0002679C File Offset: 0x0002499C
	internal static HandleRef getCPtr(HydratedProgressionTreeResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000BFA RID: 3066 RVA: 0x000267B3 File Offset: 0x000249B3
	internal static HandleRef swigRelease(HydratedProgressionTreeResponse obj)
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

	// Token: 0x06000BFB RID: 3067 RVA: 0x000267EC File Offset: 0x000249EC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_HydratedProgressionTreeResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000BFC RID: 3068 RVA: 0x0002686C File Offset: 0x00024A6C
	public static HydratedProgressionTreeResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.HydratedProgressionTreeResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		HydratedProgressionTreeResponse result = (intPtr == IntPtr.Zero) ? null : new HydratedProgressionTreeResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170001A5 RID: 421
	// (get) Token: 0x06000BFE RID: 3070 RVA: 0x000268CC File Offset: 0x00024ACC
	// (set) Token: 0x06000BFD RID: 3069 RVA: 0x000268A9 File Offset: 0x00024AA9
	public ProgressionTree Tree
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.HydratedProgressionTreeResponse_Tree_get(this.swigCPtr);
			ProgressionTree result = (intPtr == IntPtr.Zero) ? null : new ProgressionTree(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.HydratedProgressionTreeResponse_Tree_set(this.swigCPtr, ProgressionTree.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001A6 RID: 422
	// (get) Token: 0x06000C00 RID: 3072 RVA: 0x0002692C File Offset: 0x00024B2C
	// (set) Token: 0x06000BFF RID: 3071 RVA: 0x00026909 File Offset: 0x00024B09
	public TreeNodeVector Nodes
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.HydratedProgressionTreeResponse_Nodes_get(this.swigCPtr);
			TreeNodeVector result = (intPtr == IntPtr.Zero) ? null : new TreeNodeVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.HydratedProgressionTreeResponse_Nodes_set(this.swigCPtr, TreeNodeVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001A7 RID: 423
	// (get) Token: 0x06000C02 RID: 3074 RVA: 0x0002698C File Offset: 0x00024B8C
	// (set) Token: 0x06000C01 RID: 3073 RVA: 0x00026969 File Offset: 0x00024B69
	public ProgressionTrack Track
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.HydratedProgressionTreeResponse_Track_get(this.swigCPtr);
			ProgressionTrack result = (intPtr == IntPtr.Zero) ? null : new ProgressionTrack(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.HydratedProgressionTreeResponse_Track_set(this.swigCPtr, ProgressionTrack.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000C03 RID: 3075 RVA: 0x000269C9 File Offset: 0x00024BC9
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.HydratedProgressionTreeResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000C04 RID: 3076 RVA: 0x000269E4 File Offset: 0x00024BE4
	public HydratedProgressionTreeResponse() : this(MothershipApiPINVOKE.new_HydratedProgressionTreeResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000272 RID: 626
	private HandleRef swigCPtr;
}
