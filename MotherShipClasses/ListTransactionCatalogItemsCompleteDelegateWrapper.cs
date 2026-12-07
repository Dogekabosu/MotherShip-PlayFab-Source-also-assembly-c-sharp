using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200015D RID: 349
public class ListTransactionCatalogItemsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06001087 RID: 4231 RVA: 0x0003391B File Offset: 0x00031B1B
	internal ListTransactionCatalogItemsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListTransactionCatalogItemsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001088 RID: 4232 RVA: 0x00033937 File Offset: 0x00031B37
	internal static HandleRef getCPtr(ListTransactionCatalogItemsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001089 RID: 4233 RVA: 0x0003394E File Offset: 0x00031B4E
	internal static HandleRef swigRelease(ListTransactionCatalogItemsCompleteDelegateWrapper obj)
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

	// Token: 0x0600108A RID: 4234 RVA: 0x00033988 File Offset: 0x00031B88
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListTransactionCatalogItemsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600108B RID: 4235 RVA: 0x00033A08 File Offset: 0x00031C08
	public ListTransactionCatalogItemsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListTransactionCatalogItemsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600108C RID: 4236 RVA: 0x00033A29 File Offset: 0x00031C29
	private void SwigDirectorConnect()
	{
		ListTransactionCatalogItemsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListTransactionCatalogItemsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListTransactionCatalogItemsCompleteDelegateWrapper.SwigDelegateListTransactionCatalogItemsCompleteDelegateWrapper_0(ListTransactionCatalogItemsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListTransactionCatalogItemsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600108D RID: 4237 RVA: 0x00033A68 File Offset: 0x00031C68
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListTransactionCatalogItemsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600108E RID: 4238 RVA: 0x00033B35 File Offset: 0x00031D35
	[MonoPInvokeCallback(typeof(ListTransactionCatalogItemsCompleteDelegateWrapper.SwigDelegateListTransactionCatalogItemsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListTransactionCatalogItemsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000326 RID: 806
	private HandleRef swigCPtr;

	// Token: 0x04000327 RID: 807
	protected static ListTransactionCatalogItemsCompleteDelegateWrapper selfInstance;

	// Token: 0x04000328 RID: 808
	private ListTransactionCatalogItemsCompleteDelegateWrapper.SwigDelegateListTransactionCatalogItemsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000329 RID: 809
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200037B RID: 891
	// (Invoke) Token: 0x06004700 RID: 18176
	public delegate void SwigDelegateListTransactionCatalogItemsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
