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
	/// BTBDS_UseGear, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBTBDS_UseGear :
		IBTTaskFunc
	{
		/// <remarks>
		/// ActionIdentifier: 'ActionIdentifier' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Tags: { Tags: null }, SourceEntity: 0, ActionBundleGuid: "00000000-0000-0000-0000-000000000000", Alias: { Hash: 0 }, ActionIndex: -1, IgnoreConcurrentActions: false, IgnoreNoInputActions: false } in Morrison.<br/>
		/// </remarks>
		IActionIdentifier ActionIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BehaviorEvaluationMode: 'BehaviorSnippetEvaluationMode' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 4 in Morrison.<br/>
		/// </remarks>
		BehaviorSnippetEvaluationMode BehaviorEvaluationMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CancelActionIfInterrupted: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool CancelActionIfInterrupted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
