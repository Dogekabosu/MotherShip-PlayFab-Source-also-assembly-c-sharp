using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000148 RID: 328
public class ListOffersDisplayCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000F93 RID: 3987 RVA: 0x00030A0C File Offset: 0x0002EC0C
	internal ListOffersDisplayCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListOffersDisplayCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000F94 RID: 3988 RVA: 0x00030A28 File Offset: 0x0002EC28
	internal static HandleRef getCPtr(ListOffersDisplayCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000F95 RID: 3989 RVA: 0x00030A3F File Offset: 0x0002EC3F
	internal static HandleRef swigRelease(ListOffersDisplayCompleteDelegateWrapper obj)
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

	// Token: 0x06000F96 RID: 3990 RVA: 0x00030A78 File Offset: 0x0002EC78
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListOffersDisplayCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000F97 RID: 3991 RVA: 0x00030AF8 File Offset: 0x0002ECF8
	public ListOffersDisplayCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListOffersDisplayCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000F98 RID: 3992 RVA: 0x00030B19 File Offset: 0x0002ED19
	private void SwigDirectorConnect()
	{
		ListOffersDisplayCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListOffersDisplayCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListOffersDisplayCompleteDelegateWrapper.SwigDelegateListOffersDisplayCompleteDelegateWrapper_0(ListOffersDisplayCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListOffersDisplayCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000F99 RID: 3993 RVA: 0x00030B58 File Offset: 0x0002ED58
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListOffersDisplayCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000F9A RID: 3994 RVA: 0x00030C25 File Offset: 0x0002EE25
	[MonoPInvokeCallback(typeof(ListOffersDisplayCompleteDelegateWrapper.SwigDelegateListOffersDisplayCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListOffersDisplayCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040002F8 RID: 760
	private HandleRef swigCPtr;

	// Token: 0x040002F9 RID: 761
	protected static ListOffersDisplayCompleteDelegateWrapper selfInstance;

	// Token: 0x040002FA RID: 762
	private ListOffersDisplayCompleteDelegateWrapper.SwigDelegateListOffersDisplayCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040002FB RID: 763
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000373 RID: 883
	// (Invoke) Token: 0x060046DE RID: 18142
	public delegate void SwigDelegateListOffersDisplayCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
