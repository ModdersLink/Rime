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
	/// AimAssistCollisionBoneData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IAimAssistCollisionBoneData :
		IDataContainer
	{
		/// <remarks>
		/// SnapAim: 'AimAssistCollisionBoneSnapAimData' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, none in Glacier, Kingston.<br/>
		/// Default: { Point_Priorities_BoneUnderReticle: { EndPriority: 0, StartPriority: 0, MidPriority: 0 }, Point_Priorities: { EndPriority: 0, StartPriority: 0, MidPriority: 0 }, Bounding_LengthScale: 1.0, Bounding_RadiusScale: 1.0, Point_LengthScale: 1.0 } in Beyond, Excalibur, FC25, FC26, Madden26, Talladega, { Bounding_LengthScale: 1.0, Bounding_RadiusScale: 1.0, Point_LengthScale: 1.0, Point_Priorities: { StartPriority: 0, MidPriority: 0, EndPriority: 0 }, Point_Priorities_BoneUnderReticle: { StartPriority: 0, MidPriority: 0, EndPriority: 0 } } in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, { _field_0x78957c26: { _field_0x37c63a2c: 0, _field_0x1a21e55e: 0, _field_0xee3b3869: 0 }, _field_0xb96c3f4a: { _field_0x37c63a2c: 0, _field_0x1a21e55e: 0, _field_0xee3b3869: 0 }, _field_0x474afd7c: 1.0, _field_0xab18d7d2: 1.0, _field_0xae91c309: 1.0 } in Dingo, { Point_Priorities: { MidPriority: 0, StartPriority: 0, EndPriority: 0 }, Point_Priorities_BoneUnderReticle: { MidPriority: 0, StartPriority: 0, EndPriority: 0 }, Point_LengthScale: 1.0, Bounding_LengthScale: 1.0, Bounding_RadiusScale: 1.0 } in Dingo_1.0.32.5, { Bounding_LengthScale: 1.0, Bounding_RadiusScale: 1.0, Point_LengthScale: 1.0, Point_Priorities: { StartPriority: 0, MidPriority: 0, EndPriority: 0, AimAssistCollisionBonePrioritiesDataAggregateReference: { Item: null } }, Point_Priorities_BoneUnderReticle: { StartPriority: 0, MidPriority: 0, EndPriority: 0, AimAssistCollisionBonePrioritiesDataAggregateReference: { Item: null } }, AimAssistCollisionBoneSnapAimDataAggregateReference: { Item: null } } in Glacier, { Point_Priorities: { StartPriority: 0, MidPriority: 0, EndPriority: 0 }, Point_Priorities_BoneUnderReticle: { StartPriority: 0, MidPriority: 0, EndPriority: 0 }, Bounding_LengthScale: 1.0, Bounding_RadiusScale: 1.0, Point_LengthScale: 1.0 } in Incom, PVZGW3, Walrus, { Point_Priorities_BoneUnderReticle: { AimAssistCollisionBonePrioritiesDataAggregateReference: { Item: null }, StartPriority: 0, MidPriority: 0, EndPriority: 0 }, Point_Priorities: { AimAssistCollisionBonePrioritiesDataAggregateReference: { Item: null }, StartPriority: 0, MidPriority: 0, EndPriority: 0 }, AimAssistCollisionBoneSnapAimDataAggregateReference: { Item: null }, Point_LengthScale: 1.0, Bounding_LengthScale: 1.0, Bounding_RadiusScale: 1.0 } in Kingston, { Point_Priorities_BoneUnderReticle: { EndPriority: 0, StartPriority: 0, MidPriority: 0 }, Point_Priorities: { EndPriority: 0, StartPriority: 0, MidPriority: 0 }, Bounding_LengthScale: 0.0, Bounding_RadiusScale: 0.0, Point_LengthScale: 0.0 } in Madden25, { Point_Priorities: { EndPriority: 0, MidPriority: 0, StartPriority: 0 }, Point_Priorities_BoneUnderReticle: { EndPriority: 0, MidPriority: 0, StartPriority: 0 }, Bounding_RadiusScale: 1.0, Point_LengthScale: 1.0, Bounding_LengthScale: 1.0 } in Morrison, { Point_Priorities_BoneUnderReticle: { EndPriority: 0, MidPriority: 0, StartPriority: 0 }, Point_Priorities: { EndPriority: 0, MidPriority: 0, StartPriority: 0 }, Point_LengthScale: 1.0, Bounding_RadiusScale: 1.0, Bounding_LengthScale: 1.0 } in Roboto.<br/>
		/// </remarks>
		IAimAssistCollisionBoneSnapAimData SnapAim
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LengthScale: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, 0.0 in Madden25.<br/>
		/// </remarks>
		float LengthScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimAssistCollisionBoneDataAggregateReference: 'PackedEnumerationInt' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Item: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt AimAssistCollisionBoneDataAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
