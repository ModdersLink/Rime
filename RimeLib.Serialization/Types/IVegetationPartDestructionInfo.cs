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
	/// VegetationPartDestructionInfo, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IVegetationPartDestructionInfo
	{
		/// <remarks>
		/// Objects: 'GameObjectData[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<IGameObjectData?> Objects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourcePartIndex: 'Int32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		int SourcePartIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnObjectsCullingParams: 'VegetationCullingParams' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Tunguska.<br/>
		/// Default: { DebrisCullDistance: 150.0, DebrisCullDistanceOutsideView: 15.0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IVegetationCullingParams SpawnObjectsCullingParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
