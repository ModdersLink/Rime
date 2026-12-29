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
	/// FrontlineCapShipStatusList, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IFrontlineCapShipStatusList :
		IDataContainer
	{
		/// <remarks>
		/// Ships: 'FrontlineCapShipStatus[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IFrontlineCapShipStatus?> Ships
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
