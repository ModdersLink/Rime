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
	/// ListProviderComponent, declared in FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26, Glacier.<br/>
	/// </remarks>
	public interface IListProviderComponent :
		IEcsComponent
	{
		/// <remarks>
		/// ListSource: 'BindingObjectAndPathDescription' in FC26, Glacier.<br/>
		/// Flags: none in FC26, Glacier.<br/>
		/// Default: { Object: { ComponentType: { Asset: null, TypeInfo: null }, SourceAsset: null, DataContextName: "", EntityHandle: { State: 0 }, FindObjectMethod: 0, ExcludeSelf: false }, Expression: "" } in FC26, { Object: { ComponentType: { TypeInfo: null, Asset: null }, SourceAsset: null, EntityHandle: { State: 0 }, DataContextName: "", FindObjectMethod: 0, ExcludeSelf: false }, Expression: "" } in Glacier.<br/>
		/// </remarks>
		IBindingObjectAndPathDescription ListSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListLength: 'Int32' in FC26, Glacier.<br/>
		/// Flags: Blittable in FC26, Glacier.<br/>
		/// Default: 0 in FC26, Glacier.<br/>
		/// </remarks>
		int ListLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
