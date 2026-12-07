using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000211 RID: 529
public class RunTransactionCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600396E RID: 14702 RVA: 0x00055614 File Offset: 0x00053814
	internal RunTransactionCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RunTransactionCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600396F RID: 14703 RVA: 0x00055630 File Offset: 0x00053830
	internal static HandleRef getCPtr(RunTransactionCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003970 RID: 14704 RVA: 0x00055647 File Offset: 0x00053847
	internal static HandleRef swigRelease(RunTransactionCompleteServerDelegateWrapper obj)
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

	// Token: 0x06003971 RID: 14705 RVA: 0x00055680 File Offset: 0x00053880
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RunTransactionCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003972 RID: 14706 RVA: 0x00055700 File Offset: 0x00053900
	public RunTransactionCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_RunTransactionCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003973 RID: 14707 RVA: 0x00055721 File Offset: 0x00053921
	private void SwigDirectorConnect()
	{
		RunTransactionCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", RunTransactionCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new RunTransactionCompleteServerDelegateWrapper.SwigDelegateRunTransactionCompleteServerDelegateWrapper_0(RunTransactionCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.RunTransactionCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003974 RID: 14708 RVA: 0x00055760 File Offset: 0x00053960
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(RunTransactionCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003975 RID: 14709 RVA: 0x0005582D File Offset: 0x00053A2D
	[MonoPInvokeCallback(typeof(RunTransactionCompleteServerDelegateWrapper.SwigDelegateRunTransactionCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		RunTransactionCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040004C2 RID: 1218
	private HandleRef swigCPtr;

	// Token: 0x040004C3 RID: 1219
	protected static RunTransactionCompleteServerDelegateWrapper selfInstance;

	// Token: 0x040004C4 RID: 1220
	private RunTransactionCompleteServerDelegateWrapper.SwigDelegateRunTransactionCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x040004C5 RID: 1221
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003B5 RID: 949
	// (Invoke) Token: 0x06004835 RID: 18485
	public delegate void SwigDelegateRunTransactionCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
