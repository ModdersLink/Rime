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
	/// MEComboPrimer, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of MEStatusEffect.MaxStacks: 1 in Contact.<br/>
	/// Default of MEStatusEffect.MaxStacksRefreshBehavior: 1 in Contact.<br/>
	/// </remarks>
	public interface IMEComboPrimer :
		IMEStatusEffect
	{
		/// <remarks>
		/// OpposingPrimerTag: 'BWTimelineTagRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { TagHash: 0 } in Contact.<br/>
		/// </remarks>
		IBWTimelineTagRef OpposingPrimerTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxMagnitude: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? MaxMagnitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimedMagnitude: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? PrimedMagnitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MagnitudeFalloffPerSecond: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? MagnitudeFalloffPerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MagnitudeFalloffDelay: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? MagnitudeFalloffDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComboDetonation: 'MEImpactPackage' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEImpactPackage? ComboDetonation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
