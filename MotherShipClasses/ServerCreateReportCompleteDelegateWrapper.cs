using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200021E RID: 542
public class ServerCreateReportCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060039EE RID: 14830 RVA: 0x00056F7C File Offset: 0x0005517C
	internal ServerCreateReportCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerCreateReportCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060039EF RID: 14831 RVA: 0x00056F98 File Offset: 0x00055198
	internal static HandleRef getCPtr(ServerCreateReportCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060039F0 RID: 14832 RVA: 0x00056FAF File Offset: 0x000551AF
	internal static HandleRef swigRelease(ServerCreateReportCompleteDelegateWrapper obj)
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

	// Token: 0x060039F1 RID: 14833 RVA: 0x00056FE8 File Offset: 0x000551E8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerCreateReportCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060039F2 RID: 14834 RVA: 0x00057068 File Offset: 0x00055268
	public ServerCreateReportCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ServerCreateReportCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060039F3 RID: 14835 RVA: 0x00057089 File Offset: 0x00055289
	private void SwigDirectorConnect()
	{
		ServerCreateReportCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ServerCreateReportCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ServerCreateReportCompleteDelegateWrapper.SwigDelegateServerCreateReportCompleteDelegateWrapper_0(ServerCreateReportCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ServerCreateReportCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060039F4 RID: 14836 RVA: 0x000570C8 File Offset: 0x000552C8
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ServerCreateReportCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060039F5 RID: 14837 RVA: 0x00057195 File Offset: 0x00055395
	[MonoPInvokeCallback(typeof(ServerCreateReportCompleteDelegateWrapper.SwigDelegateServerCreateReportCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ServerCreateReportCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040004DB RID: 1243
	private HandleRef swigCPtr;

	// Token: 0x040004DC RID: 1244
	protected static ServerCreateReportCompleteDelegateWrapper selfInstance;

	// Token: 0x040004DD RID: 1245
	private ServerCreateReportCompleteDelegateWrapper.SwigDelegateServerCreateReportCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040004DE RID: 1246
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003B9 RID: 953
	// (Invoke) Token: 0x06004845 RID: 18501
	public delegate void SwigDelegateServerCreateReportCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
