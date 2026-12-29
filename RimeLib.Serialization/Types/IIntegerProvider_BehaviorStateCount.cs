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
	/// IntegerProvider_BehaviorStateCount, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IIntegerProvider_BehaviorStateCount :
		IIntegerProvider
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
	}
}
