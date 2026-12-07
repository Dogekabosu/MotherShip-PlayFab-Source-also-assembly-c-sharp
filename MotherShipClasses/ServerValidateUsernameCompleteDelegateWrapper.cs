using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000229 RID: 553
public class ServerValidateUsernameCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003A56 RID: 14934 RVA: 0x00058528 File Offset: 0x00056728
	internal ServerValidateUsernameCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerValidateUsernameCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003A57 RID: 14935 RVA: 0x00058544 File Offset: 0x00056744
	internal static HandleRef getCPtr(ServerValidateUsernameCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003A58 RID: 14936 RVA: 0x0005855B File Offset: 0x0005675B
	internal static HandleRef swigRelease(ServerValidateUsernameCompleteDelegateWrapper obj)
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

	// Token: 0x06003A59 RID: 14937 RVA: 0x00058594 File Offset: 0x00056794
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerValidateUsernameCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003A5A RID: 14938 RVA: 0x00058614 File Offset: 0x00056814
	public ServerValidateUsernameCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ServerValidateUsernameCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003A5B RID: 14939 RVA: 0x00058635 File Offset: 0x00056835
	private void SwigDirectorConnect()
	{
		ServerValidateUsernameCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ServerValidateUsernameCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ServerValidateUsernameCompleteDelegateWrapper.SwigDelegateServerValidateUsernameCompleteDelegateWrapper_0(ServerValidateUsernameCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ServerValidateUsernameCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003A5C RID: 14940 RVA: 0x00058674 File Offset: 0x00056874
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ServerValidateUsernameCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003A5D RID: 14941 RVA: 0x00058741 File Offset: 0x00056941
	[MonoPInvokeCallback(typeof(ServerValidateUsernameCompleteDelegateWrapper.SwigDelegateServerValidateUsernameCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ServerValidateUsernameCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040004F2 RID: 1266
	private HandleRef swigCPtr;

	// Token: 0x040004F3 RID: 1267
	protected static ServerValidateUsernameCompleteDelegateWrapper selfInstance;

	// Token: 0x040004F4 RID: 1268
	private ServerValidateUsernameCompleteDelegateWrapper.SwigDelegateServerValidateUsernameCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040004F5 RID: 1269
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003BD RID: 957
	// (Invoke) Token: 0x06004855 RID: 18517
	public delegate void SwigDelegateServerValidateUsernameCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
