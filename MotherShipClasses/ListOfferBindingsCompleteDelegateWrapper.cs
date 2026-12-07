using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000142 RID: 322
public class ListOfferBindingsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000F57 RID: 3927 RVA: 0x0002FE18 File Offset: 0x0002E018
	internal ListOfferBindingsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListOfferBindingsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000F58 RID: 3928 RVA: 0x0002FE34 File Offset: 0x0002E034
	internal static HandleRef getCPtr(ListOfferBindingsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000F59 RID: 3929 RVA: 0x0002FE4B File Offset: 0x0002E04B
	internal static HandleRef swigRelease(ListOfferBindingsCompleteDelegateWrapper obj)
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

	// Token: 0x06000F5A RID: 3930 RVA: 0x0002FE84 File Offset: 0x0002E084
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListOfferBindingsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000F5B RID: 3931 RVA: 0x0002FF04 File Offset: 0x0002E104
	public ListOfferBindingsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListOfferBindingsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000F5C RID: 3932 RVA: 0x0002FF25 File Offset: 0x0002E125
	private void SwigDirectorConnect()
	{
		ListOfferBindingsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListOfferBindingsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListOfferBindingsCompleteDelegateWrapper.SwigDelegateListOfferBindingsCompleteDelegateWrapper_0(ListOfferBindingsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListOfferBindingsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000F5D RID: 3933 RVA: 0x0002FF64 File Offset: 0x0002E164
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListOfferBindingsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000F5E RID: 3934 RVA: 0x00030031 File Offset: 0x0002E231
	[MonoPInvokeCallback(typeof(ListOfferBindingsCompleteDelegateWrapper.SwigDelegateListOfferBindingsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListOfferBindingsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040002EA RID: 746
	private HandleRef swigCPtr;

	// Token: 0x040002EB RID: 747
	protected static ListOfferBindingsCompleteDelegateWrapper selfInstance;

	// Token: 0x040002EC RID: 748
	private ListOfferBindingsCompleteDelegateWrapper.SwigDelegateListOfferBindingsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040002ED RID: 749
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000371 RID: 881
	// (Invoke) Token: 0x060046D6 RID: 18134
	public delegate void SwigDelegateListOfferBindingsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
