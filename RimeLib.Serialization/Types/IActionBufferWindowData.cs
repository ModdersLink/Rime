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
	/// ActionBufferWindowData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IActionBufferWindowData :
		IActionBranchBaseData
	{
		/// <remarks>
		/// ActionIdentifier: 'ActionIdentifier' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { Tags: { Tags: null }, ActionBundleGuid: "00000000-0000-0000-0000-000000000000", ActionIndex: -1, Alias: -1, IgnoreNoInputActions: false } in Beyond, { Tags: { Tags: null }, SourceEntity: 0, ActionBundleGuid: "00000000-0000-0000-0000-000000000000", Alias: { Hash: 0 }, ActionIndex: -1, IgnoreConcurrentActions: false, IgnoreNoInputActions: false } in Morrison.<br/>
		/// </remarks>
		IActionIdentifier ActionIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BranchCondition: 'BoolProvider' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IBoolProvider? BranchCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
