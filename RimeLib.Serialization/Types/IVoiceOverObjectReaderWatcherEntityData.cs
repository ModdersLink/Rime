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
	/// VoiceOverObjectReaderWatcherEntityData, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IVoiceOverObjectReaderWatcherEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of VoiceOverObjectReaderWatcherEntityData.VoObjectPropertiesArray, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IVoiceOverNamedValue?&gt;: 'VoiceOverNamedValue[]' from Casablanca, Glacier, Kingston.<br/>
		/// IList&lt;IVoObjectPropertiesReader&gt;: 'VoObjectPropertiesReader[]' from Walrus.<br/>
		/// </remarks>
		public union VoObjectPropertiesArrayUnion(IList<IVoiceOverNamedValue?>, IList<IVoObjectPropertiesReader>);

		/// <remarks>
		/// VoObjectPropertiesArray: 'VoiceOverNamedValue[]' in Casablanca, Glacier, Kingston, 'VoObjectPropertiesReader[]' in Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		VoObjectPropertiesArrayUnion VoObjectPropertiesArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
