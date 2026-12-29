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
	/// VoiceOverObjectReaderEntityData, declared in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IVoiceOverObjectReaderEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of VoiceOverObjectReaderEntityData.VoObjectPropertiesArray, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IVoiceOverNamedValue?&gt;: 'VoiceOverNamedValue[]' from Casablanca, Glacier, Kingston.<br/>
		/// IList&lt;IVoObjectPropertiesReader&gt;: 'VoObjectPropertiesReader[]' from Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		public union VoObjectPropertiesArrayUnion(IList<IVoiceOverNamedValue?>, IList<IVoObjectPropertiesReader>);

		/// <remarks>
		/// VoObjectPropertiesArray: 'VoiceOverNamedValue[]' in Casablanca, Glacier, Kingston, 'VoObjectPropertiesReader[]' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		VoObjectPropertiesArrayUnion VoObjectPropertiesArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
