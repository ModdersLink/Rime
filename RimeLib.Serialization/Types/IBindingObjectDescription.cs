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
	/// BindingObjectDescription, declared in FC25, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Glacier.<br/>
	/// </remarks>
	public interface IBindingObjectDescription
	{
		/// <remarks>
		/// ComponentType: 'ClassInfoRef' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// Default: { Asset: null, TypeInfo: null } in FC25, FC26, { TypeInfo: null, Asset: null } in Glacier.<br/>
		/// </remarks>
		IClassInfoRef ComponentType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceAsset: 'Asset' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// </remarks>
		IAsset? SourceAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataContextName: 'CString' in FC25, FC26, Glacier.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26, Glacier.<br/>
		/// Default: "" in FC25, FC26, Glacier.<br/>
		/// </remarks>
		string DataContextName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntityHandle: 'EcsEntityHandle' in FC25, FC26, Glacier.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier.<br/>
		/// Default: { State: 0 } in FC25, FC26, Glacier.<br/>
		/// </remarks>
		IEcsEntityHandle EntityHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FindObjectMethod: 'FindObjectMethod' in FC25, FC26, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Glacier.<br/>
		/// Default: 0 in FC25, FC26, Glacier.<br/>
		/// </remarks>
		FindObjectMethod FindObjectMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeSelf: 'Boolean' in FC25, FC26, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Glacier.<br/>
		/// Default: false in FC25, FC26, Glacier.<br/>
		/// </remarks>
		bool ExcludeSelf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
