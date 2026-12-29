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
	/// PartySelectionUI, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IPartySelectionUI :
		IDataContainer
	{
		/// <remarks>
		/// PartyMemberSelectionUI: 'PartyMemberSelectionUI[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IPartyMemberSelectionUI?> PartyMemberSelectionUI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
