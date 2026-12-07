using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000221 RID: 545
public class ServerGetBulkSubscriptionsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003A10 RID: 14864 RVA: 0x000575C4 File Offset: 0x000557C4
	internal ServerGetBulkSubscriptionsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerGetBulkSubscriptionsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003A11 RID: 14865 RVA: 0x000575E0 File Offset: 0x000557E0
	internal static HandleRef getCPtr(ServerGetBulkSubscriptionsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003A12 RID: 14866 RVA: 0x000575F7 File Offset: 0x000557F7
	internal static HandleRef swigRelease(ServerGetBulkSubscriptionsCompleteDelegateWrapper obj)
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

	// Token: 0x06003A13 RID: 14867 RVA: 0x00057630 File Offset: 0x00055830
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerGetBulkSubscriptionsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003A14 RID: 14868 RVA: 0x000576B0 File Offset: 0x000558B0
	public ServerGetBulkSubscriptionsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ServerGetBulkSubscriptionsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003A15 RID: 14869 RVA: 0x000576D1 File Offset: 0x000558D1
	private void SwigDirectorConnect()
	{
		ServerGetBulkSubscriptionsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ServerGetBulkSubscriptionsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ServerGetBulkSubscriptionsCompleteDelegateWrapper.SwigDelegateServerGetBulkSubscriptionsCompleteDelegateWrapper_0(ServerGetBulkSubscriptionsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ServerGetBulkSubscriptionsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003A16 RID: 14870 RVA: 0x00057710 File Offset: 0x00055910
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ServerGetBulkSubscriptionsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003A17 RID: 14871 RVA: 0x000577DD File Offset: 0x000559DD
	[MonoPInvokeCallback(typeof(ServerGetBulkSubscriptionsCompleteDelegateWrapper.SwigDelegateServerGetBulkSubscriptionsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ServerGetBulkSubscriptionsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040004E1 RID: 1249
	private HandleRef swigCPtr;

	// Token: 0x040004E2 RID: 1250
	protected static ServerGetBulkSubscriptionsCompleteDelegateWrapper selfInstance;

	// Token: 0x040004E3 RID: 1251
	private ServerGetBulkSubscriptionsCompleteDelegateWrapper.SwigDelegateServerGetBulkSubscriptionsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040004E4 RID: 1252
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003BA RID: 954
	// (Invoke) Token: 0x06004849 RID: 18505
	public delegate void SwigDelegateServerGetBulkSubscriptionsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
