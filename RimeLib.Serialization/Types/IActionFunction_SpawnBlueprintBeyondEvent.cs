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
	/// ActionFunction_SpawnBlueprintBeyondEvent, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IActionFunction_SpawnBlueprintBeyondEvent :
		IActionFunction_SpawnBlueprintEvent
	{
		/// <remarks>
		/// Reason: 'CString' in Beyond.<br/>
		/// Flags: LayoutImmutable in Beyond.<br/>
		/// Default: "" in Beyond.<br/>
		/// </remarks>
		string Reason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Key: 'BlackboardKey' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBlackboardKey? Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
