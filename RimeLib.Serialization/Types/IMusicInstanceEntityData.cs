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
	/// MusicInstanceEntityData, declared in Beyond, Incom, Morrison, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom, Morrison, Walrus.<br/>
	/// </remarks>
	public interface IMusicInstanceEntityData :
		IEntityData
	{
		/// <remarks>
		/// ExcludedEvents: 'AudioGraphEvent[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IAudioGraphEvent?> ExcludedEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MusicAssetGUID: 'Guid' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Beyond, Morrison.<br/>
		/// </remarks>
		Guid MusicAssetGUID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnStopAllBehavior: 'MusicInstance_StopBehavior' in Beyond, Incom, Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison, Walrus.<br/>
		/// Default: 0 in Beyond, Incom, Morrison, Walrus.<br/>
		/// </remarks>
		MusicInstance_StopBehavior OnStopAllBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnPatchEventBehavior: 'MusicInstance_OnPatchEventBehavior' in Beyond, Incom, Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison, Walrus.<br/>
		/// Default: 0 in Beyond, Incom, Morrison, Walrus.<br/>
		/// </remarks>
		MusicInstance_OnPatchEventBehavior OnPatchEventBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeOutTime: 'Float32' in Beyond, Incom, Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison, Walrus.<br/>
		/// Default: 3.0 in Beyond, Incom, Morrison, Walrus.<br/>
		/// </remarks>
		float FadeOutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeInLaunchChunk: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool IncludeInLaunchChunk
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sound: 'SoundAsset' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		ISoundAsset? Sound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
