using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020001C9 RID: 457
public class MothershipWebSocketDelegateWrapper : IDisposable
{
	// Token: 0x060033E9 RID: 13289 RVA: 0x000473D5 File Offset: 0x000455D5
	internal MothershipWebSocketDelegateWrapper(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060033EA RID: 13290 RVA: 0x000473F1 File Offset: 0x000455F1
	internal static HandleRef getCPtr(MothershipWebSocketDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060033EB RID: 13291 RVA: 0x00047408 File Offset: 0x00045608
	internal static HandleRef swigRelease(MothershipWebSocketDelegateWrapper obj)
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

	// Token: 0x060033EC RID: 13292 RVA: 0x00047440 File Offset: 0x00045640
	~MothershipWebSocketDelegateWrapper()
	{
		this.Dispose(false);
	}

	// Token: 0x060033ED RID: 13293 RVA: 0x00047470 File Offset: 0x00045670
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060033EE RID: 13294 RVA: 0x00047480 File Offset: 0x00045680
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipWebSocketDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x060033EF RID: 13295 RVA: 0x000474F8 File Offset: 0x000456F8
	public virtual bool CreateConnection(MothershipOpenWebSocketEventArgs request)
	{
		bool result = MothershipApiPINVOKE.MothershipWebSocketDelegateWrapper_CreateConnection(this.swigCPtr, MothershipOpenWebSocketEventArgs.getCPtr(request));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060033F0 RID: 13296 RVA: 0x00047518 File Offset: 0x00045718
	public virtual bool CloseConnection(MothershipCloseWebSocketEventArgs request)
	{
		bool result = MothershipApiPINVOKE.MothershipWebSocketDelegateWrapper_CloseConnection(this.swigCPtr, MothershipCloseWebSocketEventArgs.getCPtr(request));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060033F1 RID: 13297 RVA: 0x00047538 File Offset: 0x00045738
	public MothershipWebSocketDelegateWrapper() : this(MothershipApiPINVOKE.new_MothershipWebSocketDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060033F2 RID: 13298 RVA: 0x0004755C File Offset: 0x0004575C
	private void SwigDirectorConnect()
	{
		MothershipWebSocketDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("CreateConnection", MothershipWebSocketDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new MothershipWebSocketDelegateWrapper.SwigDelegateMothershipWebSocketDelegateWrapper_0(MothershipWebSocketDelegateWrapper.SwigDirectorMethodCreateConnection);
		}
		if (this.SwigDerivedClassHasMethod("CloseConnection", MothershipWebSocketDelegateWrapper.swigMethodTypes1))
		{
			this.swigDelegate1 = new MothershipWebSocketDelegateWrapper.SwigDelegateMothershipWebSocketDelegateWrapper_1(MothershipWebSocketDelegateWrapper.SwigDirectorMethodCloseConnection);
		}
		MothershipApiPINVOKE.MothershipWebSocketDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0, this.swigDelegate1);
	}

	// Token: 0x060033F3 RID: 13299 RVA: 0x000475D0 File Offset: 0x000457D0
	private bool SwigDerivedClassHasMethod(string methodName, Type[] methodTypes)
	{
		foreach (MethodInfo methodInfo in base.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
		{
			if (!(methodInfo.DeclaringType == null) && !(methodInfo.Name != methodName))
			{
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (parameters.Length == methodTypes.Length)
				{
					bool flag = true;
					for (int j = 0; j < parameters.Length; j++)
					{
						if (parameters[j].ParameterType != methodTypes[j])
						{
							flag = false;
							break;
						}
					}
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(MothershipWebSocketDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060033F4 RID: 13300 RVA: 0x0004769D File Offset: 0x0004589D
	[MonoPInvokeCallback(typeof(MothershipWebSocketDelegateWrapper.SwigDelegateMothershipWebSocketDelegateWrapper_0))]
	private static bool SwigDirectorMethodCreateConnection(IntPtr request)
	{
		return MothershipWebSocketDelegateWrapper.selfInstance.CreateConnection(new MothershipOpenWebSocketEventArgs(request, false));
	}

	// Token: 0x060033F5 RID: 13301 RVA: 0x000476B0 File Offset: 0x000458B0
	[MonoPInvokeCallback(typeof(MothershipWebSocketDelegateWrapper.SwigDelegateMothershipWebSocketDelegateWrapper_1))]
	private static bool SwigDirectorMethodCloseConnection(IntPtr request)
	{
		return MothershipWebSocketDelegateWrapper.selfInstance.CloseConnection(new MothershipCloseWebSocketEventArgs(request, false));
	}

	// Token: 0x0400040E RID: 1038
	private HandleRef swigCPtr;

	// Token: 0x0400040F RID: 1039
	protected static MothershipWebSocketDelegateWrapper selfInstance;

	// Token: 0x04000410 RID: 1040
	protected bool swigCMemOwn;

	// Token: 0x04000411 RID: 1041
	private MothershipWebSocketDelegateWrapper.SwigDelegateMothershipWebSocketDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000412 RID: 1042
	private MothershipWebSocketDelegateWrapper.SwigDelegateMothershipWebSocketDelegateWrapper_1 swigDelegate1;

	// Token: 0x04000413 RID: 1043
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipOpenWebSocketEventArgs)
	};

	// Token: 0x04000414 RID: 1044
	private static Type[] swigMethodTypes1 = new Type[]
	{
		typeof(MothershipCloseWebSocketEventArgs)
	};

	// Token: 0x02000394 RID: 916
	// (Invoke) Token: 0x06004791 RID: 18321
	public delegate bool SwigDelegateMothershipWebSocketDelegateWrapper_0(IntPtr request);

	// Token: 0x02000395 RID: 917
	// (Invoke) Token: 0x06004795 RID: 18325
	public delegate bool SwigDelegateMothershipWebSocketDelegateWrapper_1(IntPtr request);
}
