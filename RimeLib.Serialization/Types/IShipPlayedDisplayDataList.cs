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
	/// ShipPlayedDisplayDataList, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IShipPlayedDisplayDataList :
		IDataContainer
	{
		/// <remarks>
		/// Ships: 'ShipPlayedDisplayData[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IShipPlayedDisplayData?> Ships
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
