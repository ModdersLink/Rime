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
	/// WrapSaveSlotManagementEntityData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IWrapSaveSlotManagementEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of WrapSaveSlotManagementEntityData.ThumbnailCameraCarRelativePosition, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3: 'Vec3' from Excalibur.<br/>
		/// ISlidyVec3: 'SlidyVec3' from Genesis, Roboto.<br/>
		/// </remarks>
		public union ThumbnailCameraCarRelativePositionUnion(IVec3, ISlidyVec3);

		/// <summary>
		/// The type of WrapSaveSlotManagementEntityData.ThumbnailCameraCarRelativeTarget, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3: 'Vec3' from Excalibur.<br/>
		/// ISlidyVec3: 'SlidyVec3' from Genesis, Roboto.<br/>
		/// </remarks>
		public union ThumbnailCameraCarRelativeTargetUnion(IVec3, ISlidyVec3);

		/// <remarks>
		/// ThumbnailCameraCarRelativePosition: 'Vec3' in Excalibur, 'SlidyVec3' in Genesis, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Blittable in Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur, { X: 0.0, Y: 0.0, Z: 0.0 } in Genesis, { Z: 0.0, Y: 0.0, X: 0.0 } in Roboto.<br/>
		/// </remarks>
		ThumbnailCameraCarRelativePositionUnion ThumbnailCameraCarRelativePosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThumbnailCameraCarRelativeTarget: 'Vec3' in Excalibur, 'SlidyVec3' in Genesis, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Blittable in Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur, { X: 0.0, Y: 0.0, Z: 0.0 } in Genesis, { Z: 0.0, Y: 0.0, X: 0.0 } in Roboto.<br/>
		/// </remarks>
		ThumbnailCameraCarRelativeTargetUnion ThumbnailCameraCarRelativeTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThumbnailScreenshotDelayEvents: 'CString[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<string> ThumbnailScreenshotDelayEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThumbnailInfo: 'ThumbnailCreationInfo' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { HeightResize: 0, WidthResize: 0, WidthRatio: 0.8, HAnchor: 0.5, VAnchor: 0.5, HeightRatio: 0.25 } in Excalibur, { HAnchor: 0.5, VAnchor: 0.5, WidthRatio: 0.8, HeightRatio: 0.25, WidthResize: 0, HeightResize: 0 } in Genesis, { HeightRatio: 0.25, VAnchor: 0.5, HeightResize: 0, WidthRatio: 0.8, WidthResize: 0, HAnchor: 0.5 } in Roboto.<br/>
		/// </remarks>
		IThumbnailCreationInfo ThumbnailInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeaderMaxSize: 'UInt32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 500000 in Genesis.<br/>
		/// </remarks>
		uint HeaderMaxSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ButtonMappings: 'WrapSaveSlotManagerButtonMappings' in Genesis, Roboto.<br/>
		/// Flags: Blittable in Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { ModifierButton: 154, SaveButton: 79 } in Genesis, { SaveButton: 2009811455, ModifierButton: 2009811455 } in Roboto.<br/>
		/// </remarks>
		IWrapSaveSlotManagerButtonMappings ButtonMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsManualSavingAllowed: 'Boolean' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: false in Genesis, Roboto.<br/>
		/// </remarks>
		bool IsManualSavingAllowed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
