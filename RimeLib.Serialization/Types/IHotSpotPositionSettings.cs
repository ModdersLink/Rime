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
	/// HotSpotPositionSettings, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IHotSpotPositionSettings
	{
		/// <remarks>
		/// RandomOffsetRange: 'Vec3' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec3 RandomOffsetRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnPositions: 'Vec3[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IVec3> SpawnPositions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialPositionCoordinateType: 'InitialPositionCoordinateTypeEnum' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		InitialPositionCoordinateTypeEnum InitialPositionCoordinateType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropName: 'CString' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// Default: "" in Madden26.<br/>
		/// </remarks>
		string PropName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerIndex: 'PlayerIndexEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: -1 in Madden26.<br/>
		/// </remarks>
		PlayerIndexEnum PlayerIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialPositioningType: 'HotSpotPositioningTypeEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0 in Madden26.<br/>
		/// </remarks>
		HotSpotPositioningTypeEnum InitialPositioningType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerSide: 'Side' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 255 in Madden26.<br/>
		/// </remarks>
		Side PlayerSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
