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
	/// MMVoronoiItem, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IMMVoronoiItem
	{
		/// <summary>
		/// The type of MMVoronoiItem.Asset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachineBaseControllerData?: 'MotionMachineBaseControllerData' from Glacier.<br/>
		/// ICharacterStateBaseControllerData?: 'CharacterStateBaseControllerData' from Kingston.<br/>
		/// </remarks>
		public union AssetUnion(IMotionMachineBaseControllerData?, ICharacterStateBaseControllerData?);

		/// <remarks>
		/// Asset: 'MotionMachineBaseControllerData' in Glacier, 'CharacterStateBaseControllerData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		AssetUnion Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PosItem: 'Vec2' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec2 PosItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XAxis: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool XAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Snap: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool Snap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
