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
	/// TacticInfo, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface ITacticInfo
	{
		/// <remarks>
		/// Tactic: 'ETacticType' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: -1 in PVZGW1, 0 in PVZGW2.<br/>
		/// </remarks>
		ETacticType Tactic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weight: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float Weight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
