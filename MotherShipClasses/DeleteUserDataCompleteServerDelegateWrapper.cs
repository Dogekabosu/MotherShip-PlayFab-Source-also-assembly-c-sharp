using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200009A RID: 154
public class DeleteUserDataCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000755 RID: 1877 RVA: 0x00017E18 File Offset: 0x00016018
	internal DeleteUserDataCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteUserDataCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000756 RID: 1878 RVA: 0x00017E34 File Offset: 0x00016034
	internal static HandleRef getCPtr(DeleteUserDataCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000757 RID: 1879 RVA: 0x00017E4B File Offset: 0x0001604B
	internal static HandleRef swigRelease(DeleteUserDataCompleteServerDelegateWrapper obj)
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

	// Token: 0x06000758 RID: 1880 RVA: 0x00017E84 File Offset: 0x00016084
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteUserDataCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000759 RID: 1881 RVA: 0x00017F04 File Offset: 0x00016104
	public DeleteUserDataCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_DeleteUserDataCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600075A RID: 1882 RVA: 0x00017F25 File Offset: 0x00016125
	private void SwigDirectorConnect()
	{
		DeleteUserDataCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", DeleteUserDataCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new DeleteUserDataCompleteServerDelegateWrapper.SwigDelegateDeleteUserDataCompleteServerDelegateWrapper_0(DeleteUserDataCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.DeleteUserDataCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600075B RID: 1883 RVA: 0x00017F64 File Offset: 0x00016164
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(DeleteUserDataCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600075C RID: 1884 RVA: 0x00018031 File Offset: 0x00016231
	[MonoPInvokeCallback(typeof(DeleteUserDataCompleteServerDelegateWrapper.SwigDelegateDeleteUserDataCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		DeleteUserDataCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000176 RID: 374
	private HandleRef swigCPtr;

	// Token: 0x04000177 RID: 375
	protected static DeleteUserDataCompleteServerDelegateWrapper selfInstance;

	// Token: 0x04000178 RID: 376
	private DeleteUserDataCompleteServerDelegateWrapper.SwigDelegateDeleteUserDataCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000179 RID: 377
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000333 RID: 819
	// (Invoke) Token: 0x060045CC RID: 17868
	public delegate void SwigDelegateDeleteUserDataCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
