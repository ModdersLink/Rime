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
	/// PlayerHotspotDataAsset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IPlayerHotspotDataAsset :
		IAsset
	{
		/// <remarks>
		/// Jersey: 'JerseyHotspots' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { ArmBand: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Team: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, NameArcTangent: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Name: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, NumberBack: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, NumberFront: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, NameArcCenter: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } } in FC25, FC26.<br/>
		/// </remarks>
		IJerseyHotspots Jersey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shorts: 'ShortsHotspots' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Team: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Number: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } } in FC25, FC26.<br/>
		/// </remarks>
		IShortsHotspots Shorts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompetitionList: 'CompetitionHotspots[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICompetitionHotspots> CompetitionList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
