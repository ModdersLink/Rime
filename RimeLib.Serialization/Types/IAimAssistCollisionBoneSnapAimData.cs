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
	/// AimAssistCollisionBoneSnapAimData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous | ValueType in Casablanca, Incom, PVZGW3, Roboto, Walrus, ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAimAssistCollisionBoneSnapAimData
	{
		/// <remarks>
		/// Point_Priorities_BoneUnderReticle: 'AimAssistCollisionBonePrioritiesData' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, none in Glacier, Kingston.<br/>
		/// Default: { EndPriority: 0, StartPriority: 0, MidPriority: 0 } in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Talladega, { StartPriority: 0, MidPriority: 0, EndPriority: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, { MidPriority: 0, StartPriority: 0, EndPriority: 0 } in Dingo_1.0.32.5, { StartPriority: 0, MidPriority: 0, EndPriority: 0, AimAssistCollisionBonePrioritiesDataAggregateReference: { Item: null } } in Glacier, { AimAssistCollisionBonePrioritiesDataAggregateReference: { Item: null }, StartPriority: 0, MidPriority: 0, EndPriority: 0 } in Kingston, { EndPriority: 0, MidPriority: 0, StartPriority: 0 } in Morrison, Roboto.<br/>
		/// </remarks>
		IAimAssistCollisionBonePrioritiesData Point_Priorities_BoneUnderReticle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Point_Priorities: 'AimAssistCollisionBonePrioritiesData' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, none in Glacier, Kingston.<br/>
		/// Default: { EndPriority: 0, StartPriority: 0, MidPriority: 0 } in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Talladega, { StartPriority: 0, MidPriority: 0, EndPriority: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, { MidPriority: 0, StartPriority: 0, EndPriority: 0 } in Dingo_1.0.32.5, { StartPriority: 0, MidPriority: 0, EndPriority: 0, AimAssistCollisionBonePrioritiesDataAggregateReference: { Item: null } } in Glacier, { AimAssistCollisionBonePrioritiesDataAggregateReference: { Item: null }, StartPriority: 0, MidPriority: 0, EndPriority: 0 } in Kingston, { EndPriority: 0, MidPriority: 0, StartPriority: 0 } in Morrison, Roboto.<br/>
		/// </remarks>
		IAimAssistCollisionBonePrioritiesData Point_Priorities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bounding_LengthScale: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float Bounding_LengthScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bounding_RadiusScale: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float Bounding_RadiusScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Point_LengthScale: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float Point_LengthScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x78957c26: 'AimAssistCollisionBonePrioritiesData' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0x37c63a2c: 0, _field_0x1a21e55e: 0, _field_0xee3b3869: 0 } in Dingo.<br/>
		/// </remarks>
		IAimAssistCollisionBonePrioritiesData _field_0x78957c26
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb96c3f4a: 'AimAssistCollisionBonePrioritiesData' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0x37c63a2c: 0, _field_0x1a21e55e: 0, _field_0xee3b3869: 0 } in Dingo.<br/>
		/// </remarks>
		IAimAssistCollisionBonePrioritiesData _field_0xb96c3f4a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x474afd7c: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x474afd7c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xab18d7d2: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xab18d7d2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xae91c309: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xae91c309
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimAssistCollisionBoneSnapAimDataAggregateReference: 'PackedEnumerationInt' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Item: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt AimAssistCollisionBoneSnapAimDataAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
