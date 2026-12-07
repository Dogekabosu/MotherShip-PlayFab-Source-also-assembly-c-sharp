using System;
using System.Runtime.InteropServices;

// Token: 0x020001D3 RID: 467
public class NodeReference : IDisposable
{
	// Token: 0x06003471 RID: 13425 RVA: 0x00048AAB File Offset: 0x00046CAB
	internal NodeReference(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003472 RID: 13426 RVA: 0x00048AC7 File Offset: 0x00046CC7
	internal static HandleRef getCPtr(NodeReference obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003473 RID: 13427 RVA: 0x00048ADE File Offset: 0x00046CDE
	internal static HandleRef swigRelease(NodeReference obj)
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

	// Token: 0x06003474 RID: 13428 RVA: 0x00048B18 File Offset: 0x00046D18
	~NodeReference()
	{
		this.Dispose(false);
	}

	// Token: 0x06003475 RID: 13429 RVA: 0x00048B48 File Offset: 0x00046D48
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003476 RID: 13430 RVA: 0x00048B58 File Offset: 0x00046D58
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_NodeReference(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170003FC RID: 1020
	// (get) Token: 0x06003478 RID: 13432 RVA: 0x00048BEB File Offset: 0x00046DEB
	// (set) Token: 0x06003477 RID: 13431 RVA: 0x00048BD0 File Offset: 0x00046DD0
	public string node_id
	{
		get
		{
			string result = MothershipApiPINVOKE.NodeReference_node_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.NodeReference_node_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003479 RID: 13433 RVA: 0x00048C05 File Offset: 0x00046E05
	public bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.NodeReference_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600347A RID: 13434 RVA: 0x00048C20 File Offset: 0x00046E20
	public bool ToJson(SWIGTYPE_p_rapidjson__Value nodeRef, SWIGTYPE_p_rapidjson__Document body)
	{
		bool result = MothershipApiPINVOKE.NodeReference_ToJson(this.swigCPtr, SWIGTYPE_p_rapidjson__Value.getCPtr(nodeRef), SWIGTYPE_p_rapidjson__Document.getCPtr(body));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600347B RID: 13435 RVA: 0x00048C46 File Offset: 0x00046E46
	public NodeReference() : this(MothershipApiPINVOKE.new_NodeReference(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000426 RID: 1062
	private HandleRef swigCPtr;

	// Token: 0x04000427 RID: 1063
	protected bool swigCMemOwn;
}
