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
	/// VehicleSlotEntityData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IVehicleSlotEntityData :
		IEntityData,
		IVehicleEntryProviderData
	{
		/// <remarks>
		/// Location: 'LinearTransform' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		ILinearTransform Location
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemReference: 'ItemWrt' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IItemWrt? ItemReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckGroundCollision: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: true in Excalibur.<br/>
		/// </remarks>
		bool CheckGroundCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSnapToGround: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool UseSnapToGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysSpawnOnItemUpdated: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool AlwaysSpawnOnItemUpdated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NeedsDynoPresentation: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool NeedsDynoPresentation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoLoad: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool AutoLoad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsCustomizationVehicle: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool IsCustomizationVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BytevaultLiveryCategory: 'CString' in Roboto.<br/>
		/// Flags: LayoutImmutable in Roboto.<br/>
		/// Default: "" in Roboto.<br/>
		/// </remarks>
		string BytevaultLiveryCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemUserNativeData: 'Int64' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		long ItemUserNativeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Item: 'ItemWrt' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IItemWrt? Item
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveToTransformOnOwnershipObtained: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: false in Roboto.<br/>
		/// </remarks>
		bool MoveToTransformOnOwnershipObtained
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
