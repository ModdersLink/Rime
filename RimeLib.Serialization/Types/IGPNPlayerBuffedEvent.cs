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
	/// GPNPlayerBuffedEvent, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// Default of PrioritisedUIGameEvent.UIGameEventPriority: 6 in Incom.<br/>
	/// </remarks>
	public interface IGPNPlayerBuffedEvent :
		IPrioritisedUIGameEvent
	{
		/// <remarks>
		/// AllyAICharacter: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		int AllyAICharacter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BuffText: 'LocalizedString' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ILocalizedString? BuffText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllyName: 'LocalizedString' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ILocalizedString? AllyName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllyPlayerId: 'WSPlayerIdData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IWSPlayerIdData? AllyPlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BufferIsPlayer: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool BufferIsPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BufferHasControllable: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool BufferHasControllable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
