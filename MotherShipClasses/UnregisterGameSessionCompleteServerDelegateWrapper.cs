using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000275 RID: 629
public class UnregisterGameSessionCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003F4E RID: 16206 RVA: 0x00064DA8 File Offset: 0x00062FA8
	internal UnregisterGameSessionCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UnregisterGameSessionCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003F4F RID: 16207 RVA: 0x00064DC4 File Offset: 0x00062FC4
	internal static HandleRef getCPtr(UnregisterGameSessionCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003F50 RID: 16208 RVA: 0x00064DDB File Offset: 0x00062FDB
	internal static HandleRef swigRelease(UnregisterGameSessionCompleteServerDelegateWrapper obj)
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

	// Token: 0x06003F51 RID: 16209 RVA: 0x00064E14 File Offset: 0x00063014
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UnregisterGameSessionCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003F52 RID: 16210 RVA: 0x00064E94 File Offset: 0x00063094
	public UnregisterGameSessionCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_UnregisterGameSessionCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003F53 RID: 16211 RVA: 0x00064EB5 File Offset: 0x000630B5
	private void SwigDirectorConnect()
	{
		UnregisterGameSessionCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UnregisterGameSessionCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UnregisterGameSessionCompleteServerDelegateWrapper.SwigDelegateUnregisterGameSessionCompleteServerDelegateWrapper_0(UnregisterGameSessionCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UnregisterGameSessionCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003F54 RID: 16212 RVA: 0x00064EF4 File Offset: 0x000630F4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UnregisterGameSessionCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003F55 RID: 16213 RVA: 0x00064FC1 File Offset: 0x000631C1
	[MonoPInvokeCallback(typeof(UnregisterGameSessionCompleteServerDelegateWrapper.SwigDelegateUnregisterGameSessionCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UnregisterGameSessionCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400057C RID: 1404
	private HandleRef swigCPtr;

	// Token: 0x0400057D RID: 1405
	protected static UnregisterGameSessionCompleteServerDelegateWrapper selfInstance;

	// Token: 0x0400057E RID: 1406
	private UnregisterGameSessionCompleteServerDelegateWrapper.SwigDelegateUnregisterGameSessionCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400057F RID: 1407
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003D8 RID: 984
	// (Invoke) Token: 0x060048DD RID: 18653
	public delegate void SwigDelegateUnregisterGameSessionCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
