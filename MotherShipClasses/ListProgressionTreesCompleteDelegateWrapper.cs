using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000154 RID: 340
public class ListProgressionTreesCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600100B RID: 4107 RVA: 0x000321B8 File Offset: 0x000303B8
	internal ListProgressionTreesCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListProgressionTreesCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600100C RID: 4108 RVA: 0x000321D4 File Offset: 0x000303D4
	internal static HandleRef getCPtr(ListProgressionTreesCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600100D RID: 4109 RVA: 0x000321EB File Offset: 0x000303EB
	internal static HandleRef swigRelease(ListProgressionTreesCompleteDelegateWrapper obj)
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

	// Token: 0x0600100E RID: 4110 RVA: 0x00032224 File Offset: 0x00030424
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListProgressionTreesCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600100F RID: 4111 RVA: 0x000322A4 File Offset: 0x000304A4
	public ListProgressionTreesCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListProgressionTreesCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06001010 RID: 4112 RVA: 0x000322C5 File Offset: 0x000304C5
	private void SwigDirectorConnect()
	{
		ListProgressionTreesCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListProgressionTreesCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListProgressionTreesCompleteDelegateWrapper.SwigDelegateListProgressionTreesCompleteDelegateWrapper_0(ListProgressionTreesCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListProgressionTreesCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06001011 RID: 4113 RVA: 0x00032304 File Offset: 0x00030504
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListProgressionTreesCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06001012 RID: 4114 RVA: 0x000323D1 File Offset: 0x000305D1
	[MonoPInvokeCallback(typeof(ListProgressionTreesCompleteDelegateWrapper.SwigDelegateListProgressionTreesCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListProgressionTreesCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000313 RID: 787
	private HandleRef swigCPtr;

	// Token: 0x04000314 RID: 788
	protected static ListProgressionTreesCompleteDelegateWrapper selfInstance;

	// Token: 0x04000315 RID: 789
	private ListProgressionTreesCompleteDelegateWrapper.SwigDelegateListProgressionTreesCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000316 RID: 790
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000377 RID: 887
	// (Invoke) Token: 0x060046EE RID: 18158
	public delegate void SwigDelegateListProgressionTreesCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
