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
	/// LevelAudioObstructionAsset, declared in Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Venice.<br/>
	/// </remarks>
	public interface ILevelAudioObstructionAsset :
		IAsset
	{
		/// <remarks>
		/// MaterialMap: 'AudioObstructionMaterialInfo[]' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// </remarks>
		IList<IAudioObstructionMaterialInfo> MaterialMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrequencySlewRate: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 24000.0 in Venice.<br/>
		/// </remarks>
		float FrequencySlewRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GainSlewRate: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 1.0 in Venice.<br/>
		/// </remarks>
		float GainSlewRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRaycastDistanceSquared: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 1000.0 in Venice.<br/>
		/// </remarks>
		float MaxRaycastDistanceSquared
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
