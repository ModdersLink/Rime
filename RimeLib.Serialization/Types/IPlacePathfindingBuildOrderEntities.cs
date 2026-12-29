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
	/// PlacePathfindingBuildOrderEntities, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IPlacePathfindingBuildOrderEntities :
		IOperation
	{
		/// <remarks>
		/// TerrainPlayableSize: 'HighResTerrainSize' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 512 in Contact.<br/>
		/// </remarks>
		HighResTerrainSize TerrainPlayableSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathfindingTypeAsset: 'PathfindingTypeAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IPathfindingTypeAsset? PathfindingTypeAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
