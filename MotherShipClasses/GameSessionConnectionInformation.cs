using System;
using System.Runtime.InteropServices;

// Token: 0x020000B5 RID: 181
public class GameSessionConnectionInformation : IDisposable
{
	// Token: 0x0600086D RID: 2157 RVA: 0x0001B211 File Offset: 0x00019411
	internal GameSessionConnectionInformation(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600086E RID: 2158 RVA: 0x0001B22D File Offset: 0x0001942D
	internal static HandleRef getCPtr(GameSessionConnectionInformation obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600086F RID: 2159 RVA: 0x0001B244 File Offset: 0x00019444
	internal static HandleRef swigRelease(GameSessionConnectionInformation obj)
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

	// Token: 0x06000870 RID: 2160 RVA: 0x0001B27C File Offset: 0x0001947C
	~GameSessionConnectionInformation()
	{
		this.Dispose(false);
	}

	// Token: 0x06000871 RID: 2161 RVA: 0x0001B2AC File Offset: 0x000194AC
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000872 RID: 2162 RVA: 0x0001B2BC File Offset: 0x000194BC
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GameSessionConnectionInformation(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000145 RID: 325
	// (get) Token: 0x06000874 RID: 2164 RVA: 0x0001B34F File Offset: 0x0001954F
	// (set) Token: 0x06000873 RID: 2163 RVA: 0x0001B334 File Offset: 0x00019534
	public string host
	{
		get
		{
			string result = MothershipApiPINVOKE.GameSessionConnectionInformation_host_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GameSessionConnectionInformation_host_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000146 RID: 326
	// (get) Token: 0x06000876 RID: 2166 RVA: 0x0001B384 File Offset: 0x00019584
	// (set) Token: 0x06000875 RID: 2165 RVA: 0x0001B369 File Offset: 0x00019569
	public int port
	{
		get
		{
			int result = MothershipApiPINVOKE.GameSessionConnectionInformation_port_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GameSessionConnectionInformation_port_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000877 RID: 2167 RVA: 0x0001B39E File Offset: 0x0001959E
	public GameSessionConnectionInformation() : this(MothershipApiPINVOKE.new_GameSessionConnectionInformation(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001B2 RID: 434
	private HandleRef swigCPtr;

	// Token: 0x040001B3 RID: 435
	protected bool swigCMemOwn;

	// Token: 0x040001B4 RID: 436
	public static readonly string host_name = MothershipApiPINVOKE.GameSessionConnectionInformation_host_name_get();

	// Token: 0x040001B5 RID: 437
	public static readonly string port_name = MothershipApiPINVOKE.GameSessionConnectionInformation_port_name_get();
}
