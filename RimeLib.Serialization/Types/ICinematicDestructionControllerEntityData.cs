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
	/// CinematicDestructionControllerEntityData, declared in Contact, Incom, Pamplona, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface ICinematicDestructionControllerEntityData :
		IEntityData
	{
		/// <remarks>
		/// SourceAsset: 'CinematicDestructionAsset' in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: none in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		ICinematicDestructionAsset? SourceAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputPipeResults: 'CinematicDestructionOutputPipeResult[]' in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: none in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<ICinematicDestructionOutputPipeResult?> OutputPipeResults
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalTime: 'Float32' in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Default: 0.0 in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		float ExternalTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivePlaybackSequence: 'Int32' in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Default: 0 in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		int ActivePlaybackSequence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaybackSequences: 'CinematicDestructionPlaybackSequence[]' in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: none in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<ICinematicDestructionPlaybackSequence> PlaybackSequences
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Default: true in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartPaused: 'Boolean' in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Default: true in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		bool StartPaused
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoStart: 'Boolean' in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Default: true in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		bool AutoStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoPause: 'Boolean' in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Default: true in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		bool AutoPause
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Priority: 'Int64' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 1000000000 in Pamplona.<br/>
		/// </remarks>
		long Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
