///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// BindingObjectAndPathDescription, declared in FC25, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Glacier.<br/>
	/// </remarks>
	public interface IBindingObjectAndPathDescription
	{
		/// <remarks>
		/// Object: 'BindingObjectDescription' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// Default: { ComponentType: { Asset: null, TypeInfo: null }, SourceAsset: null, DataContextName: "", EntityHandle: { State: 0 }, FindObjectMethod: 0, ExcludeSelf: false } in FC25, FC26, { ComponentType: { TypeInfo: null, Asset: null }, SourceAsset: null, EntityHandle: { State: 0 }, DataContextName: "", FindObjectMethod: 0, ExcludeSelf: false } in Glacier.<br/>
		/// </remarks>
		IBindingObjectDescription Object
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Expression: 'CString' in FC25, FC26, Glacier.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26, Glacier.<br/>
		/// Default: "" in FC25, FC26, Glacier.<br/>
		/// </remarks>
		string Expression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
