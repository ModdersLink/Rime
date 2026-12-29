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
	/// BattlepackPoolConsumableItem, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IBattlepackPoolConsumableItem :
		IDataContainer
	{
		/// <remarks>
		/// Consumable: 'ConsumableData' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IConsumableData? Consumable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Quantity: 'UInt32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1 in Havana.<br/>
		/// </remarks>
		uint Quantity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
