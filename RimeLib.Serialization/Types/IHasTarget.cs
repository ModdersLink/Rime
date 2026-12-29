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
	/// HasTarget, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IHasTarget :
		IPVZBTreeBoolProvider
	{
		/// <remarks>
		/// TargetBehaviorType: 'AiTargetBehaviorType' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 0 in PVZGW2.<br/>
		/// </remarks>
		AiTargetBehaviorType TargetBehaviorType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavReachable: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool NavReachable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Time: 'FloatProvider' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IFloatProvider? Time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompareType: 'CompareType' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		CompareType CompareType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetType: 'AiTargetBehaviorType' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1 in PVZGW3.<br/>
		/// </remarks>
		AiTargetBehaviorType TargetType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTypeData: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1 in PVZGW3.<br/>
		/// </remarks>
		int TargetTypeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NotNavReachable: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool NotNavReachable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
