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
	/// BoolProvider_CompareBehaviorState, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBoolProvider_CompareBehaviorState :
		IBoolProvider
	{
		/// <remarks>
		/// Behavior: 'BehaviorSnippetProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBehaviorSnippetProvider? Behavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// State: 'BehaviorSnippetState' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Value: -1 } in Morrison.<br/>
		/// </remarks>
		IBehaviorSnippetState State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NullReturnValue: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool NullReturnValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
