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
	/// VinylSignDistanceMap, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IVinylSignDistanceMap :
		IAsset
	{
		/// <remarks>
		/// Layers: 'VinylLayerData[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IVinylLayerData> Layers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
