using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200029B RID: 667
public class UpdateProgressionTreeBindingsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060040D7 RID: 16599 RVA: 0x000699A8 File Offset: 0x00067BA8
	internal UpdateProgressionTreeBindingsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateProgressionTreeBindingsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060040D8 RID: 16600 RVA: 0x000699C4 File Offset: 0x00067BC4
	internal static HandleRef getCPtr(UpdateProgressionTreeBindingsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060040D9 RID: 16601 RVA: 0x000699DB File Offset: 0x00067BDB
	internal static HandleRef swigRelease(UpdateProgressionTreeBindingsCompleteDelegateWrapper obj)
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

	// Token: 0x060040DA RID: 16602 RVA: 0x00069A14 File Offset: 0x00067C14
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateProgressionTreeBindingsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060040DB RID: 16603 RVA: 0x00069A94 File Offset: 0x00067C94
	public UpdateProgressionTreeBindingsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateProgressionTreeBindingsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060040DC RID: 16604 RVA: 0x00069AB5 File Offset: 0x00067CB5
	private void SwigDirectorConnect()
	{
		UpdateProgressionTreeBindingsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateProgressionTreeBindingsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateProgressionTreeBindingsCompleteDelegateWrapper.SwigDelegateUpdateProgressionTreeBindingsCompleteDelegateWrapper_0(UpdateProgressionTreeBindingsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateProgressionTreeBindingsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060040DD RID: 16605 RVA: 0x00069AF4 File Offset: 0x00067CF4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateProgressionTreeBindingsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060040DE RID: 16606 RVA: 0x00069BC1 File Offset: 0x00067DC1
	[MonoPInvokeCallback(typeof(UpdateProgressionTreeBindingsCompleteDelegateWrapper.SwigDelegateUpdateProgressionTreeBindingsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateProgressionTreeBindingsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040005C3 RID: 1475
	private HandleRef swigCPtr;

	// Token: 0x040005C4 RID: 1476
	protected static UpdateProgressionTreeBindingsCompleteDelegateWrapper selfInstance;

	// Token: 0x040005C5 RID: 1477
	private UpdateProgressionTreeBindingsCompleteDelegateWrapper.SwigDelegateUpdateProgressionTreeBindingsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040005C6 RID: 1478
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003E3 RID: 995
	// (Invoke) Token: 0x06004909 RID: 18697
	public delegate void SwigDelegateUpdateProgressionTreeBindingsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
