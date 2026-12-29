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
	/// SportsTSSettings, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Class in Madden26.<br/>
	/// </remarks>
	public interface ISportsTSSettings :
		IDataContainer
	{
		/// <remarks>
		/// LodGroupOverride: 'MeshLodGroup' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IMeshLodGroup? LodGroupOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RigamateLodGroup: 'RigamateGraphLodParam' in Madden25.<br/>
		/// Flags: Blittable in Madden25.<br/>
		/// Default: { BodyGraph3Threshold: 3.0, FaceGraphThreshold: 1.0, BodyGraph1Threshold: 1.0, BodyGraph2Threshold: 2.0 } in Madden25.<br/>
		/// </remarks>
		IRigamateGraphLodParam RigamateLodGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCustomLodDetermination: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool UseCustomLodDetermination
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RigamateQualityLevel: 'QualityLevel' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 3 in Madden26.<br/>
		/// </remarks>
		QualityLevel RigamateQualityLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RigamateFaceThreshold: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 12.0 in Madden26.<br/>
		/// </remarks>
		float RigamateFaceThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LodScale: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden26.<br/>
		/// </remarks>
		float LodScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
