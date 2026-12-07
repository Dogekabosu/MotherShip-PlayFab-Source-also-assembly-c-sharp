using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200029E RID: 670
public class UpdateProgressionTreeNodeCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060040FB RID: 16635 RVA: 0x0006A114 File Offset: 0x00068314
	internal UpdateProgressionTreeNodeCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateProgressionTreeNodeCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060040FC RID: 16636 RVA: 0x0006A130 File Offset: 0x00068330
	internal static HandleRef getCPtr(UpdateProgressionTreeNodeCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060040FD RID: 16637 RVA: 0x0006A147 File Offset: 0x00068347
	internal static HandleRef swigRelease(UpdateProgressionTreeNodeCompleteDelegateWrapper obj)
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

	// Token: 0x060040FE RID: 16638 RVA: 0x0006A180 File Offset: 0x00068380
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateProgressionTreeNodeCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060040FF RID: 16639 RVA: 0x0006A200 File Offset: 0x00068400
	public UpdateProgressionTreeNodeCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateProgressionTreeNodeCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06004100 RID: 16640 RVA: 0x0006A221 File Offset: 0x00068421
	private void SwigDirectorConnect()
	{
		UpdateProgressionTreeNodeCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateProgressionTreeNodeCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateProgressionTreeNodeCompleteDelegateWrapper.SwigDelegateUpdateProgressionTreeNodeCompleteDelegateWrapper_0(UpdateProgressionTreeNodeCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateProgressionTreeNodeCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06004101 RID: 16641 RVA: 0x0006A260 File Offset: 0x00068460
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateProgressionTreeNodeCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06004102 RID: 16642 RVA: 0x0006A32D File Offset: 0x0006852D
	[MonoPInvokeCallback(typeof(UpdateProgressionTreeNodeCompleteDelegateWrapper.SwigDelegateUpdateProgressionTreeNodeCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateProgressionTreeNodeCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040005CC RID: 1484
	private HandleRef swigCPtr;

	// Token: 0x040005CD RID: 1485
	protected static UpdateProgressionTreeNodeCompleteDelegateWrapper selfInstance;

	// Token: 0x040005CE RID: 1486
	private UpdateProgressionTreeNodeCompleteDelegateWrapper.SwigDelegateUpdateProgressionTreeNodeCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040005CF RID: 1487
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003E5 RID: 997
	// (Invoke) Token: 0x06004911 RID: 18705
	public delegate void SwigDelegateUpdateProgressionTreeNodeCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
