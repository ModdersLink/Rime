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
	/// CommandBindingDescription, declared in FC25, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Glacier.<br/>
	/// </remarks>
	public interface ICommandBindingDescription
	{
		/// <remarks>
		/// Command: 'BindingObjectAndPathDescription' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// Default: { Object: { ComponentType: { Asset: null, TypeInfo: null }, SourceAsset: null, DataContextName: "", EntityHandle: { State: 0 }, FindObjectMethod: 0, ExcludeSelf: false }, Expression: "" } in FC25, FC26, { Object: { ComponentType: { TypeInfo: null, Asset: null }, SourceAsset: null, EntityHandle: { State: 0 }, DataContextName: "", FindObjectMethod: 0, ExcludeSelf: false }, Expression: "" } in Glacier.<br/>
		/// </remarks>
		IBindingObjectAndPathDescription Command
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerEvent: 'TypeInfoRef' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// Default: { Asset: null, TypeInfo: null } in FC25, FC26, { TypeInfo: null, Asset: null } in Glacier.<br/>
		/// </remarks>
		ITypeInfoRef TriggerEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parameters: 'CommandParameterDescription[]' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// </remarks>
		IList<ICommandParameterDescription> Parameters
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
	}
}
