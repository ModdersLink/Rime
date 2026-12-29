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
	/// ViewSlotTransitionFinished, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IViewSlotTransitionFinished
	{
		/// <remarks>
		/// ViewHandle: 'EcsEntityHandle' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { State: 0 } in FC25, FC26.<br/>
		/// </remarks>
		IEcsEntityHandle ViewHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionDirection: 'EcsViewTransitionDirection' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 2117993826 in FC25, FC26.<br/>
		/// </remarks>
		EcsViewTransitionDirection TransitionDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionType: 'EcsViewTransitionType' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		EcsViewTransitionType TransitionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
