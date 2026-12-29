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
	/// BWProjectileMovementBehaviorData_MultiQuery, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWProjectileMovementBehaviorData_MultiQuery :
		IBWProjectileMovementBehaviorData_Equation
	{
		/// <remarks>
		/// CollisionQueryData: 'BWProjectileQuery[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWProjectileQuery> CollisionQueryData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
