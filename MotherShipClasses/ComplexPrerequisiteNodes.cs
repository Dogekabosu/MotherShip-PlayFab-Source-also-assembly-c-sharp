using System;
using System.Runtime.InteropServices;

// Token: 0x02000035 RID: 53
public class ComplexPrerequisiteNodes : IDisposable
{
	// Token: 0x060002EB RID: 747 RVA: 0x0000A627 File Offset: 0x00008827
	internal ComplexPrerequisiteNodes(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060002EC RID: 748 RVA: 0x0000A643 File Offset: 0x00008843
	internal static HandleRef getCPtr(ComplexPrerequisiteNodes obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060002ED RID: 749 RVA: 0x0000A65A File Offset: 0x0000885A
	internal static HandleRef swigRelease(ComplexPrerequisiteNodes obj)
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

	// Token: 0x060002EE RID: 750 RVA: 0x0000A694 File Offset: 0x00008894
	~ComplexPrerequisiteNodes()
	{
		this.Dispose(false);
	}

	// Token: 0x060002EF RID: 751 RVA: 0x0000A6C4 File Offset: 0x000088C4
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060002F0 RID: 752 RVA: 0x0000A6D4 File Offset: 0x000088D4
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ComplexPrerequisiteNodes(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000061 RID: 97
	// (get) Token: 0x060002F2 RID: 754 RVA: 0x0000A767 File Offset: 0x00008967
	// (set) Token: 0x060002F1 RID: 753 RVA: 0x0000A74C File Offset: 0x0000894C
	public string type
	{
		get
		{
			string result = MothershipApiPINVOKE.ComplexPrerequisiteNodes_type_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ComplexPrerequisiteNodes_type_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000062 RID: 98
	// (get) Token: 0x060002F4 RID: 756 RVA: 0x0000A7A4 File Offset: 0x000089A4
	// (set) Token: 0x060002F3 RID: 755 RVA: 0x0000A781 File Offset: 0x00008981
	public ComplexNodeVector nodes
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ComplexPrerequisiteNodes_nodes_get(this.swigCPtr);
			ComplexNodeVector result = (intPtr == IntPtr.Zero) ? null : new ComplexNodeVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ComplexPrerequisiteNodes_nodes_set(this.swigCPtr, ComplexNodeVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060002F5 RID: 757 RVA: 0x0000A7E1 File Offset: 0x000089E1
	public bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.ComplexPrerequisiteNodes_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060002F6 RID: 758 RVA: 0x0000A7FC File Offset: 0x000089FC
	public bool ToJson(SWIGTYPE_p_rapidjson__Value complexNode, SWIGTYPE_p_rapidjson__Document body)
	{
		bool result = MothershipApiPINVOKE.ComplexPrerequisiteNodes_ToJson(this.swigCPtr, SWIGTYPE_p_rapidjson__Value.getCPtr(complexNode), SWIGTYPE_p_rapidjson__Document.getCPtr(body));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060002F7 RID: 759 RVA: 0x0000A822 File Offset: 0x00008A22
	public bool isEmpty()
	{
		bool result = MothershipApiPINVOKE.ComplexPrerequisiteNodes_isEmpty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060002F8 RID: 760 RVA: 0x0000A83C File Offset: 0x00008A3C
	public ComplexPrerequisiteNodes() : this(MothershipApiPINVOKE.new_ComplexPrerequisiteNodes(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400007E RID: 126
	private HandleRef swigCPtr;

	// Token: 0x0400007F RID: 127
	protected bool swigCMemOwn;
}
