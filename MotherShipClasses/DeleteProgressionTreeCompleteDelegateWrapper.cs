using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000089 RID: 137
public class DeleteProgressionTreeCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060006AC RID: 1708 RVA: 0x00015ABB File Offset: 0x00013CBB
	internal DeleteProgressionTreeCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteProgressionTreeCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060006AD RID: 1709 RVA: 0x00015AD7 File Offset: 0x00013CD7
	internal static HandleRef getCPtr(DeleteProgressionTreeCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060006AE RID: 1710 RVA: 0x00015AEE File Offset: 0x00013CEE
	internal static HandleRef swigRelease(DeleteProgressionTreeCompleteDelegateWrapper obj)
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

	// Token: 0x060006AF RID: 1711 RVA: 0x00015B28 File Offset: 0x00013D28
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteProgressionTreeCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060006B0 RID: 1712 RVA: 0x00015BA8 File Offset: 0x00013DA8
	public DeleteProgressionTreeCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_DeleteProgressionTreeCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060006B1 RID: 1713 RVA: 0x00015BC9 File Offset: 0x00013DC9
	private void SwigDirectorConnect()
	{
		DeleteProgressionTreeCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", DeleteProgressionTreeCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new DeleteProgressionTreeCompleteDelegateWrapper.SwigDelegateDeleteProgressionTreeCompleteDelegateWrapper_0(DeleteProgressionTreeCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.DeleteProgressionTreeCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060006B2 RID: 1714 RVA: 0x00015C08 File Offset: 0x00013E08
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(DeleteProgressionTreeCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060006B3 RID: 1715 RVA: 0x00015CD5 File Offset: 0x00013ED5
	[MonoPInvokeCallback(typeof(DeleteProgressionTreeCompleteDelegateWrapper.SwigDelegateDeleteProgressionTreeCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		DeleteProgressionTreeCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400014D RID: 333
	private HandleRef swigCPtr;

	// Token: 0x0400014E RID: 334
	protected static DeleteProgressionTreeCompleteDelegateWrapper selfInstance;

	// Token: 0x0400014F RID: 335
	private DeleteProgressionTreeCompleteDelegateWrapper.SwigDelegateDeleteProgressionTreeCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000150 RID: 336
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200032B RID: 811
	// (Invoke) Token: 0x060045AC RID: 17836
	public delegate void SwigDelegateDeleteProgressionTreeCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
