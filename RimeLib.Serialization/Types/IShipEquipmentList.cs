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
	/// ShipEquipmentList, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IShipEquipmentList :
		IDataContainer
	{
		/// <remarks>
		/// Items: 'ShipEquipmentItem[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IShipEquipmentItem?> Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
