using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000090 RID: 144
public class DeleteSharedGroupCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060006F6 RID: 1782 RVA: 0x00016988 File Offset: 0x00014B88
	internal DeleteSharedGroupCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteSharedGroupCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060006F7 RID: 1783 RVA: 0x000169A4 File Offset: 0x00014BA4
	internal static HandleRef getCPtr(DeleteSharedGroupCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060006F8 RID: 1784 RVA: 0x000169BB File Offset: 0x00014BBB
	internal static HandleRef swigRelease(DeleteSharedGroupCompleteServerDelegateWrapper obj)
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

	// Token: 0x060006F9 RID: 1785 RVA: 0x000169F4 File Offset: 0x00014BF4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteSharedGroupCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060006FA RID: 1786 RVA: 0x00016A74 File Offset: 0x00014C74
	public DeleteSharedGroupCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_DeleteSharedGroupCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060006FB RID: 1787 RVA: 0x00016A95 File Offset: 0x00014C95
	private void SwigDirectorConnect()
	{
		DeleteSharedGroupCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", DeleteSharedGroupCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new DeleteSharedGroupCompleteServerDelegateWrapper.SwigDelegateDeleteSharedGroupCompleteServerDelegateWrapper_0(DeleteSharedGroupCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.DeleteSharedGroupCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060006FC RID: 1788 RVA: 0x00016AD4 File Offset: 0x00014CD4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(DeleteSharedGroupCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060006FD RID: 1789 RVA: 0x00016BA1 File Offset: 0x00014DA1
	[MonoPInvokeCallback(typeof(DeleteSharedGroupCompleteServerDelegateWrapper.SwigDelegateDeleteSharedGroupCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		DeleteSharedGroupCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400015D RID: 349
	private HandleRef swigCPtr;

	// Token: 0x0400015E RID: 350
	protected static DeleteSharedGroupCompleteServerDelegateWrapper selfInstance;

	// Token: 0x0400015F RID: 351
	private DeleteSharedGroupCompleteServerDelegateWrapper.SwigDelegateDeleteSharedGroupCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000160 RID: 352
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200032E RID: 814
	// (Invoke) Token: 0x060045B8 RID: 17848
	public delegate void SwigDelegateDeleteSharedGroupCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
