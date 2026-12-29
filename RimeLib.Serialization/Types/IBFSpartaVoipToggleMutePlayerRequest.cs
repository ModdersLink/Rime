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
	/// BFSpartaVoipToggleMutePlayerRequest, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFSpartaVoipToggleMutePlayerRequest :
		ISpartaPayload
	{
		/// <remarks>
		/// PersonaId: 'UInt64' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		ulong PersonaId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayName: 'CString' in Casablanca.<br/>
		/// Flags: LayoutImmutable in Casablanca.<br/>
		/// Default: "" in Casablanca.<br/>
		/// </remarks>
		string DisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mute: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool Mute
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
