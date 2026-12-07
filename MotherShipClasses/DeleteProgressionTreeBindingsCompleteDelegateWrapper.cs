using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000087 RID: 135
public class DeleteProgressionTreeBindingsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000695 RID: 1685 RVA: 0x0001563E File Offset: 0x0001383E
	internal DeleteProgressionTreeBindingsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteProgressionTreeBindingsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000696 RID: 1686 RVA: 0x0001565A File Offset: 0x0001385A
	internal static HandleRef getCPtr(DeleteProgressionTreeBindingsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000697 RID: 1687 RVA: 0x00015671 File Offset: 0x00013871
	internal static HandleRef swigRelease(DeleteProgressionTreeBindingsCompleteDelegateWrapper obj)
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

	// Token: 0x06000698 RID: 1688 RVA: 0x000156A8 File Offset: 0x000138A8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteProgressionTreeBindingsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000699 RID: 1689 RVA: 0x00015728 File Offset: 0x00013928
	public DeleteProgressionTreeBindingsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_DeleteProgressionTreeBindingsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600069A RID: 1690 RVA: 0x00015749 File Offset: 0x00013949
	private void SwigDirectorConnect()
	{
		DeleteProgressionTreeBindingsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", DeleteProgressionTreeBindingsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new DeleteProgressionTreeBindingsCompleteDelegateWrapper.SwigDelegateDeleteProgressionTreeBindingsCompleteDelegateWrapper_0(DeleteProgressionTreeBindingsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.DeleteProgressionTreeBindingsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600069B RID: 1691 RVA: 0x00015788 File Offset: 0x00013988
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(DeleteProgressionTreeBindingsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600069C RID: 1692 RVA: 0x00015855 File Offset: 0x00013A55
	[MonoPInvokeCallback(typeof(DeleteProgressionTreeBindingsCompleteDelegateWrapper.SwigDelegateDeleteProgressionTreeBindingsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		DeleteProgressionTreeBindingsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000148 RID: 328
	private HandleRef swigCPtr;

	// Token: 0x04000149 RID: 329
	protected static DeleteProgressionTreeBindingsCompleteDelegateWrapper selfInstance;

	// Token: 0x0400014A RID: 330
	private DeleteProgressionTreeBindingsCompleteDelegateWrapper.SwigDelegateDeleteProgressionTreeBindingsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400014B RID: 331
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200032A RID: 810
	// (Invoke) Token: 0x060045A8 RID: 17832
	public delegate void SwigDelegateDeleteProgressionTreeBindingsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
