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
	/// VoronoiItem, declared in Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, Walrus.<br/>
	/// </remarks>
	public interface IVoronoiItem
	{
		/// <summary>
		/// The type of VoronoiItem.Asset, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICharacterStateBaseControllerData?: 'CharacterStateBaseControllerData' from Casablanca, Incom, Walrus.<br/>
		/// IAntAsset?: 'AntAsset' from Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		public union AssetUnion(ICharacterStateBaseControllerData?, IAntAsset?);

		/// <summary>
		/// The type of VoronoiItem.PosItem, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec2: 'Vec2' from Casablanca, Incom, Walrus.<br/>
		/// IVec2Simd: 'Vec2Simd' from Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		public union PosItemUnion(IVec2, IVec2Simd);

		/// <remarks>
		/// Asset: 'CharacterStateBaseControllerData' in Casablanca, Incom, Walrus, 'AntAsset' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, Walrus.<br/>
		/// </remarks>
		AssetUnion Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PosItem: 'Vec2' in Casablanca, Incom, Walrus, 'Vec2Simd' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, FC25, Incom, Madden25, Morrison, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Casablanca, Dingo, FC25, FC26, Incom, Madden25, Madden26, Morrison, Walrus, { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		PosItemUnion PosItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XAxis: 'Boolean' in Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, FC25, Incom, Madden25, Morrison, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, Walrus.<br/>
		/// </remarks>
		bool XAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Snap: 'Boolean' in Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, FC25, Incom, Madden25, Morrison, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, Walrus.<br/>
		/// </remarks>
		bool Snap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
