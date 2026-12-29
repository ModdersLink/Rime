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
	/// AISimpleBurstFiringBehaviorData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAISimpleBurstFiringBehaviorData :
		IAIWeaponFiringBehaviorData
	{
		/// <remarks>
		/// _field_0x676dd6dd: 'BurstModifierSettings' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { TimeBetweenBurstsRange: { Max: 3.0, Min: 1.0 }, Distance: 100.0, BurstModifier: 1.0 } in Glacier.<br/>
		/// </remarks>
		IBurstModifierSettings _field_0x676dd6dd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BurstModifierNearLimit: 'BurstModifierSettings' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { TimeBetweenBurstsRange: { Max: 3.0, Min: 1.0 }, Distance: 5.0, BurstModifier: 1.0 } in Glacier.<br/>
		/// </remarks>
		IBurstModifierSettings BurstModifierNearLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeBetweenShotsRange: 'AIFloatRange' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Max: 0.3, Min: 0.1 } in Glacier, { Min: 0.1, Max: 0.3 } in Kingston.<br/>
		/// </remarks>
		IAIFloatRange TimeBetweenShotsRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumShotsPerBurstRange: 'AIIntRange' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Max: 8, Min: 3 } in Glacier, { Min: 3, Max: 8 } in Kingston.<br/>
		/// </remarks>
		IAIIntRange NumShotsPerBurstRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomBetweenBursts: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool ZoomBetweenBursts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomDuringBursts: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool ZoomDuringBursts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeBetweenBurstsRange: 'AIFloatRange' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { Min: 1.0, Max: 3.0 } in Kingston.<br/>
		/// </remarks>
		IAIFloatRange TimeBetweenBurstsRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
