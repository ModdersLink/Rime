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
	/// BindingDescription, declared in FC25, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Glacier.<br/>
	/// </remarks>
	public interface IBindingDescription
	{
		/// <remarks>
		/// Target: 'BindingObjectAndPathDescription' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// Default: { Object: { ComponentType: { Asset: null, TypeInfo: null }, SourceAsset: null, DataContextName: "", EntityHandle: { State: 0 }, FindObjectMethod: 0, ExcludeSelf: false }, Expression: "" } in FC25, FC26, { Object: { ComponentType: { TypeInfo: null, Asset: null }, SourceAsset: null, EntityHandle: { State: 0 }, DataContextName: "", FindObjectMethod: 0, ExcludeSelf: false }, Expression: "" } in Glacier.<br/>
		/// </remarks>
		IBindingObjectAndPathDescription Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValueConverter: 'FunctionTypeInfoRef' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// Default: { Asset: null, TypeInfo: null } in FC25, FC26, { TypeInfo: null, Asset: null } in Glacier.<br/>
		/// </remarks>
		IFunctionTypeInfoRef ValueConverter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sources: 'BindingObjectAndPathDescription[]' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// </remarks>
		IList<IBindingObjectAndPathDescription> Sources
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Logging: 'Boolean' in FC25, FC26, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Glacier.<br/>
		/// Default: false in FC25, FC26, Glacier.<br/>
		/// </remarks>
		bool Logging
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequireManualUpdate: 'Boolean' in FC25, FC26, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Glacier.<br/>
		/// Default: false in FC25, FC26, Glacier.<br/>
		/// </remarks>
		bool RequireManualUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateImmediately: 'Boolean' in FC25, FC26, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Glacier.<br/>
		/// Default: true in FC25, FC26, Glacier.<br/>
		/// </remarks>
		bool UpdateImmediately
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
