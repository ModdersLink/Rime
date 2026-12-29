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
	/// MusicInstanceEntityDataTemplate, declared in Beyond, Incom, Morrison, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom, Morrison, Walrus.<br/>
	/// </remarks>
	public interface IMusicInstanceEntityDataTemplate :
		ITemplate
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
		/// AppendExcludedEvents: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool AppendExcludedEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasOnStopAllBehavior: 'Boolean' in Beyond, Incom, Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison, Walrus.<br/>
		/// Default: false in Beyond, Incom, Morrison, Walrus.<br/>
		/// </remarks>
		bool HasOnStopAllBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasExcludedEvents: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasExcludedEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasOnPatchEventBehavior: 'Boolean' in Beyond, Incom, Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison, Walrus.<br/>
		/// Default: false in Beyond, Incom, Morrison, Walrus.<br/>
		/// </remarks>
		bool HasOnPatchEventBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasFadeOutTime: 'Boolean' in Beyond, Incom, Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison, Walrus.<br/>
		/// Default: false in Beyond, Incom, Morrison, Walrus.<br/>
		/// </remarks>
		bool HasFadeOutTime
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

		/// <remarks>
		/// HasSound: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool HasSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
