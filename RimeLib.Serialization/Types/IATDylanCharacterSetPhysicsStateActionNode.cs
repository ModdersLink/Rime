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
	/// ATDylanCharacterSetPhysicsStateActionNode, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IATDylanCharacterSetPhysicsStateActionNode :
		IATActionNode
	{
		/// <remarks>
		/// If: 'ATConditionInput' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IATConditionInput? If
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewState: 'DylanPhysicsState' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		DylanPhysicsState NewState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
