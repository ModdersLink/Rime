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
	/// ATBeyondCharacterComparePhysicsStateConditionNode, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IATBeyondCharacterComparePhysicsStateConditionNode :
		IATConditionNode
	{
		/// <remarks>
		/// InputState: 'ATEnumerationInput' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IATEnumerationInput? InputState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsState: 'BeyondPhysicsState' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		BeyondPhysicsState PhysicsState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
