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
	/// DiceUIViewModelBlueprintEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceUIViewModelBlueprintEntityData :
		IEntityData
	{
		/// <remarks>
		/// OutputType: 'DiceTypeInfoRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { TypeInfoRef: { TypeInfo: null, Asset: null } } in Glacier.<br/>
		/// </remarks>
		IDiceTypeInfoRef OutputType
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

		/// <remarks>
		/// InputProperties: 'DicePropertyDesc[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDicePropertyDesc> InputProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
