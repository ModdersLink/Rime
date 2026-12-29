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
	/// VeniceRichPresenceLevelDescriptionComponent, declared in MOHW, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, Venice.<br/>
	/// </remarks>
	public interface IVeniceRichPresenceLevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <summary>
		/// The type of VeniceRichPresenceLevelDescriptionComponent.PresenceMode, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IRichPresencePresenceString?: 'RichPresencePresenceString' from Venice.<br/>
		/// </remarks>
		public union PresenceModeUnion(IDataContainer?, IRichPresencePresenceString?);

		/// <remarks>
		/// PresenceMode: 'DataContainer' in MOHW, 'RichPresencePresenceString' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		PresenceModeUnion PresenceMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextValues: 'RichPresenceContextSetting[]' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		IList<IRichPresenceContextSetting> ContextValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
