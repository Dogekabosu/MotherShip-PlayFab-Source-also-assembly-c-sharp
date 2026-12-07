using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200008A RID: 138
public class DeleteProgressionTreeNodeCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060006B5 RID: 1717 RVA: 0x00015D40 File Offset: 0x00013F40
	internal DeleteProgressionTreeNodeCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteProgressionTreeNodeCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060006B6 RID: 1718 RVA: 0x00015D5C File Offset: 0x00013F5C
	internal static HandleRef getCPtr(DeleteProgressionTreeNodeCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060006B7 RID: 1719 RVA: 0x00015D73 File Offset: 0x00013F73
	internal static HandleRef swigRelease(DeleteProgressionTreeNodeCompleteDelegateWrapper obj)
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

	// Token: 0x060006B8 RID: 1720 RVA: 0x00015DAC File Offset: 0x00013FAC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteProgressionTreeNodeCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060006B9 RID: 1721 RVA: 0x00015E2C File Offset: 0x0001402C
	public DeleteProgressionTreeNodeCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_DeleteProgressionTreeNodeCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060006BA RID: 1722 RVA: 0x00015E4D File Offset: 0x0001404D
	private void SwigDirectorConnect()
	{
		DeleteProgressionTreeNodeCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", DeleteProgressionTreeNodeCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new DeleteProgressionTreeNodeCompleteDelegateWrapper.SwigDelegateDeleteProgressionTreeNodeCompleteDelegateWrapper_0(DeleteProgressionTreeNodeCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.DeleteProgressionTreeNodeCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060006BB RID: 1723 RVA: 0x00015E8C File Offset: 0x0001408C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(DeleteProgressionTreeNodeCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060006BC RID: 1724 RVA: 0x00015F59 File Offset: 0x00014159
	[MonoPInvokeCallback(typeof(DeleteProgressionTreeNodeCompleteDelegateWrapper.SwigDelegateDeleteProgressionTreeNodeCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		DeleteProgressionTreeNodeCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000151 RID: 337
	private HandleRef swigCPtr;

	// Token: 0x04000152 RID: 338
	protected static DeleteProgressionTreeNodeCompleteDelegateWrapper selfInstance;

	// Token: 0x04000153 RID: 339
	private DeleteProgressionTreeNodeCompleteDelegateWrapper.SwigDelegateDeleteProgressionTreeNodeCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000154 RID: 340
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200032C RID: 812
	// (Invoke) Token: 0x060045B0 RID: 17840
	public delegate void SwigDelegateDeleteProgressionTreeNodeCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
