using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000155 RID: 341
public class ListReportsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06001014 RID: 4116 RVA: 0x0003243C File Offset: 0x0003063C
	internal ListReportsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListReportsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001015 RID: 4117 RVA: 0x00032458 File Offset: 0x00030658
	internal static HandleRef getCPtr(ListReportsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001016 RID: 4118 RVA: 0x0003246F File Offset: 0x0003066F
	internal static HandleRef swigRelease(ListReportsCompleteDelegateWrapper obj)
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

	// Token: 0x06001017 RID: 4119 RVA: 0x000324A8 File Offset: 0x000306A8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListReportsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06001018 RID: 4120 RVA: 0x00032528 File Offset: 0x00030728
	public ListReportsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListReportsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06001019 RID: 4121 RVA: 0x00032549 File Offset: 0x00030749
	private void SwigDirectorConnect()
	{
		ListReportsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListReportsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListReportsCompleteDelegateWrapper.SwigDelegateListReportsCompleteDelegateWrapper_0(ListReportsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListReportsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600101A RID: 4122 RVA: 0x00032588 File Offset: 0x00030788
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListReportsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600101B RID: 4123 RVA: 0x00032655 File Offset: 0x00030855
	[MonoPInvokeCallback(typeof(ListReportsCompleteDelegateWrapper.SwigDelegateListReportsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListReportsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000317 RID: 791
	private HandleRef swigCPtr;

	// Token: 0x04000318 RID: 792
	protected static ListReportsCompleteDelegateWrapper selfInstance;

	// Token: 0x04000319 RID: 793
	private ListReportsCompleteDelegateWrapper.SwigDelegateListReportsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400031A RID: 794
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000378 RID: 888
	// (Invoke) Token: 0x060046F2 RID: 18162
	public delegate void SwigDelegateListReportsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
