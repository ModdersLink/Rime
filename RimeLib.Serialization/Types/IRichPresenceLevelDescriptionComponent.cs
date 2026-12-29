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
	/// RichPresenceLevelDescriptionComponent, declared in DAI, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IRichPresenceLevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <remarks>
		/// PresenceMode: 'RichPresencePresenceString' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IRichPresencePresenceString? PresenceMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextValues: 'RichPresenceContextSetting[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IRichPresenceContextSetting> ContextValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RichPresenceString: 'RichPresenceString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IRichPresenceString? RichPresenceString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
