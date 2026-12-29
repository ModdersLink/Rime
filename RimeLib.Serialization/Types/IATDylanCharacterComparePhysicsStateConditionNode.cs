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
	/// ATDylanCharacterComparePhysicsStateConditionNode, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IATDylanCharacterComparePhysicsStateConditionNode :
		IATConditionNode
	{
		/// <remarks>
		/// InputState: 'ATEnumerationInput' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IATEnumerationInput? InputState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsState: 'DylanPhysicsState' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		DylanPhysicsState PhysicsState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
