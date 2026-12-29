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
	/// SwipeGesture, declared in Dingo, Dingo_1.0.32.5, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Dingo, Dingo_1.0.32.5, FC26.<br/>
	/// </remarks>
	public interface ISwipeGesture
	{
		/// <remarks>
		/// SourceEntity: 'EcsEntityHandle' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: { State: 0 } in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IEcsEntityHandle SourceEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwipeDirection: 'Vec2' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Dingo, FC26, { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec2 SwipeDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerId: 'LocalPlayerId' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		LocalPlayerId PlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GestureState: 'GestureState' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		GestureState GestureState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
