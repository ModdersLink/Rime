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
	/// BWCSMAction_SetPlayerKinesisTarget, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// Default of BWCSMAction.SuppressClientServerDeSyncWarning: true in Beyond.<br/>
	/// </remarks>
	public interface IBWCSMAction_SetPlayerKinesisTarget :
		IBWCSMAction
	{
		/// <remarks>
		/// TargetableType: 'TargetableType' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 1366201475 in Beyond.<br/>
		/// </remarks>
		TargetableType TargetableType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
