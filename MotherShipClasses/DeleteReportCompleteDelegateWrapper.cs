using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200008D RID: 141
public class DeleteReportCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060006D8 RID: 1752 RVA: 0x00016386 File Offset: 0x00014586
	internal DeleteReportCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteReportCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060006D9 RID: 1753 RVA: 0x000163A2 File Offset: 0x000145A2
	internal static HandleRef getCPtr(DeleteReportCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060006DA RID: 1754 RVA: 0x000163B9 File Offset: 0x000145B9
	internal static HandleRef swigRelease(DeleteReportCompleteDelegateWrapper obj)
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

	// Token: 0x060006DB RID: 1755 RVA: 0x000163F0 File Offset: 0x000145F0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteReportCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060006DC RID: 1756 RVA: 0x00016470 File Offset: 0x00014670
	public DeleteReportCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_DeleteReportCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060006DD RID: 1757 RVA: 0x00016491 File Offset: 0x00014691
	private void SwigDirectorConnect()
	{
		DeleteReportCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", DeleteReportCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new DeleteReportCompleteDelegateWrapper.SwigDelegateDeleteReportCompleteDelegateWrapper_0(DeleteReportCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.DeleteReportCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060006DE RID: 1758 RVA: 0x000164D0 File Offset: 0x000146D0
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(DeleteReportCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060006DF RID: 1759 RVA: 0x0001659D File Offset: 0x0001479D
	[MonoPInvokeCallback(typeof(DeleteReportCompleteDelegateWrapper.SwigDelegateDeleteReportCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		DeleteReportCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000157 RID: 343
	private HandleRef swigCPtr;

	// Token: 0x04000158 RID: 344
	protected static DeleteReportCompleteDelegateWrapper selfInstance;

	// Token: 0x04000159 RID: 345
	private DeleteReportCompleteDelegateWrapper.SwigDelegateDeleteReportCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400015A RID: 346
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200032D RID: 813
	// (Invoke) Token: 0x060045B4 RID: 17844
	public delegate void SwigDelegateDeleteReportCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
