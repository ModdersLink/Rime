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
	/// SimpleOcclusionCameraControllerData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ISimpleOcclusionCameraControllerData :
		ICameraControllerData
	{
		/// <summary>
		/// The type of SimpleOcclusionCameraControllerData.CullNPCs, which differs between games.
		/// </summary>
		/// <remarks>
		/// bool: 'Boolean' from Beyond, Excalibur, FC25, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// IDynamicCameraBoolean: 'DynamicCameraBoolean' from Dingo_1.0.32.5, FC26, Glacier, Kingston, Madden26.<br/>
		/// </remarks>
		public union CullNPCsUnion(bool, IDynamicCameraBoolean);

		/// <summary>
		/// The type of SimpleOcclusionCameraControllerData.CullLocalPlayer, which differs between games.
		/// </summary>
		/// <remarks>
		/// bool: 'Boolean' from Beyond, Excalibur, FC25, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// IDynamicCameraBoolean: 'DynamicCameraBoolean' from Dingo_1.0.32.5, FC26, Glacier, Kingston, Madden26.<br/>
		/// </remarks>
		public union CullLocalPlayerUnion(bool, IDynamicCameraBoolean);

		/// <remarks>
		/// OcclusionTestRadius: 'DynamicCameraFloat' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: { Variable: null, Value: 0.01 } in Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IDynamicCameraFloat OcclusionTestRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullNPCs: 'Boolean' in Beyond, Excalibur, FC25, Madden25, Morrison, PVZGW3, Roboto, Talladega, 'DynamicCameraBoolean' in Dingo_1.0.32.5, FC26, Glacier, Kingston, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, PVZGW3, Roboto, Talladega, none in Dingo_1.0.32.5, FC26, Glacier, Kingston, Madden26.<br/>
		/// Default: true in Beyond, Excalibur, FC25, Morrison, PVZGW3, Roboto, Talladega, { Variable: null, Value: true } in Dingo_1.0.32.5, FC26, Glacier, Kingston, Madden26.<br/>
		/// </remarks>
		CullNPCsUnion CullNPCs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAsyncQuery: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool UseAsyncQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullLocalPlayer: 'Boolean' in Beyond, Excalibur, FC25, Madden25, Morrison, PVZGW3, Roboto, Talladega, 'DynamicCameraBoolean' in Dingo_1.0.32.5, FC26, Glacier, Kingston, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, PVZGW3, Roboto, Talladega, none in Dingo_1.0.32.5, FC26, Glacier, Kingston, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, Morrison, PVZGW3, Roboto, Talladega, { Variable: null, Value: false } in Dingo_1.0.32.5, FC26, Glacier, Kingston, Madden26.<br/>
		/// </remarks>
		CullLocalPlayerUnion CullLocalPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x87c43a34: 'DynamicCameraBoolean' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { Variable: null, Value: false } in Dingo.<br/>
		/// </remarks>
		IDynamicCameraBoolean _field_0x87c43a34
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x34fbd355: 'DynamicCameraBoolean' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { Variable: null, Value: true } in Dingo.<br/>
		/// </remarks>
		IDynamicCameraBoolean _field_0x34fbd355
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
