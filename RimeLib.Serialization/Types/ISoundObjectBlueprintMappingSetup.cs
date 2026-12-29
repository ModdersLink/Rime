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
	/// SoundObjectBlueprintMappingSetup, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface ISoundObjectBlueprintMappingSetup :
		IAsset
	{
		/// <remarks>
		/// ZoneStreamerSoundAreaMinRadius: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 100.0 in Roboto.<br/>
		/// </remarks>
		float ZoneStreamerSoundAreaMinRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelSetups: 'SoundObjectMappingLevelSetup[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ISoundObjectMappingLevelSetup?> LevelSetups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoneStreamerSoundAreaMaxRadius: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 250.0 in Roboto.<br/>
		/// </remarks>
		float ZoneStreamerSoundAreaMaxRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubWorldName: 'CString' in Roboto.<br/>
		/// Flags: LayoutImmutable in Roboto.<br/>
		/// Default: "" in Roboto.<br/>
		/// </remarks>
		string SubWorldName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
