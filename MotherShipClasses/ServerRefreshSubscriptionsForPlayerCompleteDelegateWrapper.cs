using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000226 RID: 550
public class ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003A3C RID: 14908 RVA: 0x00057F8B File Offset: 0x0005618B
	internal ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003A3D RID: 14909 RVA: 0x00057FA7 File Offset: 0x000561A7
	internal static HandleRef getCPtr(ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003A3E RID: 14910 RVA: 0x00057FBE File Offset: 0x000561BE
	internal static HandleRef swigRelease(ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper obj)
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

	// Token: 0x06003A3F RID: 14911 RVA: 0x00057FF8 File Offset: 0x000561F8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003A40 RID: 14912 RVA: 0x00058078 File Offset: 0x00056278
	public ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003A41 RID: 14913 RVA: 0x00058099 File Offset: 0x00056299
	private void SwigDirectorConnect()
	{
		ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper.SwigDelegateServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper_0(ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003A42 RID: 14914 RVA: 0x000580D8 File Offset: 0x000562D8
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003A43 RID: 14915 RVA: 0x000581A5 File Offset: 0x000563A5
	[MonoPInvokeCallback(typeof(ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper.SwigDelegateServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040004EC RID: 1260
	private HandleRef swigCPtr;

	// Token: 0x040004ED RID: 1261
	protected static ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper selfInstance;

	// Token: 0x040004EE RID: 1262
	private ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper.SwigDelegateServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040004EF RID: 1263
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003BC RID: 956
	// (Invoke) Token: 0x06004851 RID: 18513
	public delegate void SwigDelegateServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
