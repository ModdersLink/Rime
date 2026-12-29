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
	/// BWCSMAction_ConsummeAmmo, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBWCSMAction_ConsummeAmmo :
		IBWCSMAction_GearAction
	{
		/// <remarks>
		/// AmmoAmount: 'IntegerProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IIntegerProvider? AmmoAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
