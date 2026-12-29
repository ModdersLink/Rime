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
	/// Consumable, declared in DAI, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in DAI, ValueType in Venice.<br/>
	/// </remarks>
	public interface IConsumable
	{
		/// <remarks>
		/// Instance: 'Guid' in DAI, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Venice.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in DAI, Venice.<br/>
		/// </remarks>
		Guid Instance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Group: 'ConsumableGroup' in DAI, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, none in Venice.<br/>
		/// Default: 0 in DAI, Venice.<br/>
		/// </remarks>
		ConsumableGroup Group
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
