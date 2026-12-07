using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000080 RID: 128
public class DeleteMothershipTitleDataCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000649 RID: 1609 RVA: 0x00014738 File Offset: 0x00012938
	internal DeleteMothershipTitleDataCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteMothershipTitleDataCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600064A RID: 1610 RVA: 0x00014754 File Offset: 0x00012954
	internal static HandleRef getCPtr(DeleteMothershipTitleDataCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600064B RID: 1611 RVA: 0x0001476B File Offset: 0x0001296B
	internal static HandleRef swigRelease(DeleteMothershipTitleDataCompleteDelegateWrapper obj)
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

	// Token: 0x0600064C RID: 1612 RVA: 0x000147A4 File Offset: 0x000129A4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteMothershipTitleDataCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600064D RID: 1613 RVA: 0x00014824 File Offset: 0x00012A24
	public DeleteMothershipTitleDataCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_DeleteMothershipTitleDataCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600064E RID: 1614 RVA: 0x00014845 File Offset: 0x00012A45
	private void SwigDirectorConnect()
	{
		DeleteMothershipTitleDataCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", DeleteMothershipTitleDataCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new DeleteMothershipTitleDataCompleteDelegateWrapper.SwigDelegateDeleteMothershipTitleDataCompleteDelegateWrapper_0(DeleteMothershipTitleDataCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.DeleteMothershipTitleDataCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600064F RID: 1615 RVA: 0x00014884 File Offset: 0x00012A84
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(DeleteMothershipTitleDataCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000650 RID: 1616 RVA: 0x00014951 File Offset: 0x00012B51
	[MonoPInvokeCallback(typeof(DeleteMothershipTitleDataCompleteDelegateWrapper.SwigDelegateDeleteMothershipTitleDataCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		DeleteMothershipTitleDataCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000138 RID: 312
	private HandleRef swigCPtr;

	// Token: 0x04000139 RID: 313
	protected static DeleteMothershipTitleDataCompleteDelegateWrapper selfInstance;

	// Token: 0x0400013A RID: 314
	private DeleteMothershipTitleDataCompleteDelegateWrapper.SwigDelegateDeleteMothershipTitleDataCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400013B RID: 315
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000327 RID: 807
	// (Invoke) Token: 0x0600459C RID: 17820
	public delegate void SwigDelegateDeleteMothershipTitleDataCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
