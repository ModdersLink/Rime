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
	/// BWCSMAction_MapCSMStateAlias, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IBWCSMAction_MapCSMStateAlias :
		IBWCSMAction
	{
		/// <remarks>
		/// Remapping: 'CSMStateRemapping' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { AliasState: null, StateRef: null } in Contact.<br/>
		/// </remarks>
		ICSMStateRemapping Remapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
