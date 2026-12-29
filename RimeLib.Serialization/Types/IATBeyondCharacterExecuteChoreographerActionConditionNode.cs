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
	/// ATBeyondCharacterExecuteChoreographerActionConditionNode, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IATBeyondCharacterExecuteChoreographerActionConditionNode :
		IATConditionNode
	{
		/// <remarks>
		/// ActionIdentifier: 'ActionIdentifier' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Tags: { Tags: null }, ActionBundleGuid: "00000000-0000-0000-0000-000000000000", ActionIndex: -1, Alias: -1, IgnoreNoInputActions: false } in Beyond.<br/>
		/// </remarks>
		IActionIdentifier ActionIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// If: 'ATConditionInput' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IATConditionInput? If
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
