using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200021A RID: 538
public class ServerCreateBanCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060039BF RID: 14783 RVA: 0x00056724 File Offset: 0x00054924
	internal ServerCreateBanCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerCreateBanCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060039C0 RID: 14784 RVA: 0x00056740 File Offset: 0x00054940
	internal static HandleRef getCPtr(ServerCreateBanCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060039C1 RID: 14785 RVA: 0x00056757 File Offset: 0x00054957
	internal static HandleRef swigRelease(ServerCreateBanCompleteDelegateWrapper obj)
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

	// Token: 0x060039C2 RID: 14786 RVA: 0x00056790 File Offset: 0x00054990
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerCreateBanCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060039C3 RID: 14787 RVA: 0x00056810 File Offset: 0x00054A10
	public ServerCreateBanCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ServerCreateBanCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060039C4 RID: 14788 RVA: 0x00056831 File Offset: 0x00054A31
	private void SwigDirectorConnect()
	{
		ServerCreateBanCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ServerCreateBanCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ServerCreateBanCompleteDelegateWrapper.SwigDelegateServerCreateBanCompleteDelegateWrapper_0(ServerCreateBanCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ServerCreateBanCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060039C5 RID: 14789 RVA: 0x00056870 File Offset: 0x00054A70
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ServerCreateBanCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060039C6 RID: 14790 RVA: 0x0005693D File Offset: 0x00054B3D
	[MonoPInvokeCallback(typeof(ServerCreateBanCompleteDelegateWrapper.SwigDelegateServerCreateBanCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ServerCreateBanCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040004D4 RID: 1236
	private HandleRef swigCPtr;

	// Token: 0x040004D5 RID: 1237
	protected static ServerCreateBanCompleteDelegateWrapper selfInstance;

	// Token: 0x040004D6 RID: 1238
	private ServerCreateBanCompleteDelegateWrapper.SwigDelegateServerCreateBanCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040004D7 RID: 1239
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003B8 RID: 952
	// (Invoke) Token: 0x06004841 RID: 18497
	public delegate void SwigDelegateServerCreateBanCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
