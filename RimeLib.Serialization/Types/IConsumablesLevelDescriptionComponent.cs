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
	/// ConsumablesLevelDescriptionComponent, declared in DAI, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Venice.<br/>
	/// </remarks>
	public interface IConsumablesLevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <remarks>
		/// Consumables: 'Consumable[]' in DAI, Venice.<br/>
		/// Flags: none in DAI, Venice.<br/>
		/// </remarks>
		IList<IConsumable> Consumables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
