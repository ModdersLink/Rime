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
	/// DiceUIFeatureLogicBlueprintEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceUIFeatureLogicBlueprintEntityData :
		IEntityData
	{
		/// <remarks>
		/// InterfaceDesc: 'DiceUIFeatureLogicInterfaceDesc' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { InputEventInterface: { IdMappings: null, Events: null }, OutputEventInterface: { IdMappings: null, Events: null }, InputPropertyInterface: { IdMappings: null, Properties: null }, OutputPropertyInterface: { IdMappings: null, Properties: null } } in Glacier.<br/>
		/// </remarks>
		IDiceUIFeatureLogicInterfaceDesc InterfaceDesc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Components: 'GameObjectData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IGameObjectData?> Components
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
