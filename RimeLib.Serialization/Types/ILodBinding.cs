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
	/// LodBinding, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Casablanca, Contact, Excalibur, Incom, Kingston, Talladega, Walrus, ValueType in DAI, Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Havana, Jupiter, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark, Blittable | Homogeneous | ValueType in PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface ILodBinding
	{
		/// <remarks>
		/// ResetController: 'AntRef' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Kingston, Talladega, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IAntRef ResetController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableControllerUpdate: 'AntRef' in Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Excalibur, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Talladega, Warsaw, Whiteshark, none in Dingo_1.0.32.5, FC25, FC26, Glacier, MOHW, Madden25, Madden26, Morrison, NFS12, Venice, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Kingston, Talladega, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Warsaw, Whiteshark, { AssetRef: null } in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef DisableControllerUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimatableInstanceId: 'AntRef' in Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Excalibur, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Talladega, Warsaw, Whiteshark, none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Kingston, Talladega, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Warsaw, Whiteshark, { AssetRef: null } in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IAntRef AnimatableInstanceId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PixelSize: 'AntRef' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Contact, Excalibur, Incom, Kingston, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Kingston, Talladega, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact, Incom, PVZGW3, Roboto, Walrus, { AssetRef: null } in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IAntRef PixelSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisablePoseUpdate: 'AntRef' in Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Excalibur, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Talladega, Warsaw, Whiteshark, none in Dingo_1.0.32.5, FC25, FC26, Glacier, MOHW, Madden25, Madden26, Morrison, NFS12, Venice, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Kingston, Talladega, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Warsaw, Whiteshark, { AssetRef: null } in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef DisablePoseUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceFromCamera: 'AntRef' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in Dingo_1.0.32.5, FC25, FC26, Glacier, MOHW, Madden25, Madden26, Morrison, NFS12, Venice, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Kingston, Talladega, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef DistanceFromCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HadVisualUpdate: 'AntRef' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: Blittable in Beyond, Casablanca, Contact, Excalibur, Incom, Kingston, Pamplona, Talladega, Tunguska, Walrus, none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Kingston, Talladega, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Incom, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, { AssetRef: null } in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IAntRef HadVisualUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WasUnCulledThisFrame: 'AntRef' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		IAntRef WasUnCulledThisFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldBeCulled: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef ShouldBeCulled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimatableCount: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef AnimatableCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb87fe3cb: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0xb87fe3cb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd38a49e7: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0xd38a49e7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc38980ff: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0xc38980ff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf80c4bc8: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0xf80c4bc8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x61202345: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0x61202345
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableInterpolation_Bool: 'AntRef' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Havana.<br/>
		/// </remarks>
		IAntRef DisableInterpolation_Bool
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Server: 'AntRef' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { AssetRef: null } in Morrison.<br/>
		/// </remarks>
		IAntRef Server
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WasJustUnculled: 'AntRef' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { AssetRef: null } in Morrison.<br/>
		/// </remarks>
		IAntRef WasJustUnculled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternallyCalculatedDistanceFromCamera: 'AntRef' in Pamplona, Whiteshark.<br/>
		/// Flags: Blittable in Pamplona, Whiteshark.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona, Whiteshark.<br/>
		/// </remarks>
		IAntRef ExternallyCalculatedDistanceFromCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
