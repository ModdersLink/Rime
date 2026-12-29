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
	/// WSPlanetList, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IWSPlanetList :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Planets: 'WSPlanetAsset[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IWSPlanetAsset?> Planets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
