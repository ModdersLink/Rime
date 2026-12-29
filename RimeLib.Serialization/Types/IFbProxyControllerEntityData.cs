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
	/// FbProxyControllerEntityData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IFbProxyControllerEntityData :
		IEntityData
	{
		/// <remarks>
		/// CannedAnimBinding: 'FbProxyControllerEntityBinding' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Casablanca, Contact, Excalibur, Incom, Kingston, Talladega, Walrus, none in DAI, Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Havana, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { BlendOutTime: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Trigger: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Stop: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, BlendInTime: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Beyond, Excalibur, Kingston, Talladega, { Trigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Stop: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BlendInTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BlendOutTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark, { Stop: { AssetRef: null }, Trigger: { AssetRef: null }, BlendInTime: { AssetRef: null }, BlendOutTime: { AssetRef: null } } in Dingo, { Stop: { AssetRef: null }, BlendInTime: { AssetRef: null }, Trigger: { AssetRef: null }, BlendOutTime: { AssetRef: null } } in Dingo_1.0.32.5, { BlendOutTime: { AssetRef: null }, Trigger: { AssetRef: null }, Stop: { AssetRef: null }, BlendInTime: { AssetRef: null } } in FC25, FC26, Madden25, Madden26, { BlendInTime: { AssetRef: null }, BlendOutTime: { AssetRef: null }, Trigger: { AssetRef: null }, Stop: { AssetRef: null } } in Glacier, { Trigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Stop: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, Jupiter, PVZGW1, Warsaw, { Stop: { AssetRef: null }, BlendOutTime: { AssetRef: null }, BlendInTime: { AssetRef: null }, Trigger: { AssetRef: null } } in Morrison, { BlendOutTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Stop: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BlendInTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Trigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Roboto.<br/>
		/// </remarks>
		IFbProxyControllerEntityBinding CannedAnimBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PointerGameState: 'AntRef' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Kingston, Talladega, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IAntRef PointerGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationEntitySpacePriority: 'Int32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 3 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int AnimationEntitySpacePriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysClearEntitySpaceWhenInScenario: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool AlwaysClearEntitySpaceWhenInScenario
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
