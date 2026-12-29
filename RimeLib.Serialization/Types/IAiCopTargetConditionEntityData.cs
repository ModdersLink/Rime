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
	/// AiCopTargetConditionEntityData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// </remarks>
	public interface IAiCopTargetConditionEntityData :
		IAiConditionBaseEntityData
	{
		/// <remarks>
		/// Condition: 'TargetCondition' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 5 in Jupiter.<br/>
		/// </remarks>
		TargetCondition Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDistanceForTargetChange: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 100.0 in Jupiter.<br/>
		/// </remarks>
		float MinDistanceForTargetChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
