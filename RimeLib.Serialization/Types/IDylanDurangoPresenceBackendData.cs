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
	/// DylanDurangoPresenceBackendData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IDylanDurangoPresenceBackendData :
		IDurangoPresenceBackendData
	{
		/// <remarks>
		/// DefaultXdpRichPresenceString: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string DefaultXdpRichPresenceString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XdpRichPresenceLocalizedStringMap: 'XdpRichPresenceLocalizedString[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IXdpRichPresenceLocalizedString?> XdpRichPresenceLocalizedStringMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
