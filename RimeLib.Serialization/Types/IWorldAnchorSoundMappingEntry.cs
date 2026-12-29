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
	/// WorldAnchorSoundMappingEntry, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWorldAnchorSoundMappingEntry :
		IDataContainer,
		IBehaviorAudioNodeTrigger
	{
		/// <remarks>
		/// Behaviors: 'WorldAnchorAudioBehaviorData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		new IList<IWorldAnchorAudioBehaviorData?> Behaviors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorTag: 'UInt64' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		ulong AnchorTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeWidth: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 10.0 in Beyond.<br/>
		/// </remarks>
		new float FadeWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
