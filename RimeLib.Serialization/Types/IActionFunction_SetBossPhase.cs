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
	/// ActionFunction_SetBossPhase, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IActionFunction_SetBossPhase :
		IActionFunctionEvent
	{
		/// <remarks>
		/// Key: 'BlackboardKey' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBlackboardKey? Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Phase: 'Int32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 1 in Beyond.<br/>
		/// </remarks>
		int Phase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
