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
	/// ViewCarControllerEntityData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IViewCarControllerEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of ViewCarControllerEntityData.BackInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Excalibur, Roboto.<br/>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// </remarks>
		public union BackInputUnion(InputConceptIdentifier, InputConceptIdentifiers);

		/// <summary>
		/// The type of ViewCarControllerEntityData.CameraPitchInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Excalibur, Roboto.<br/>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// </remarks>
		public union CameraPitchInputUnion(InputConceptIdentifier, InputConceptIdentifiers);

		/// <summary>
		/// The type of ViewCarControllerEntityData.CameraYawInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Excalibur, Roboto.<br/>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// </remarks>
		public union CameraYawInputUnion(InputConceptIdentifier, InputConceptIdentifiers);

		/// <remarks>
		/// TargetTransform: 'LinearTransform' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Excalibur, Roboto.<br/>
		/// </remarks>
		ILinearTransform TargetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraTargetOffset: 'Vec3' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IVec3 CameraTargetOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraPositionOffset: 'Vec3' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IVec3 CameraPositionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackInput: 'InputConceptIdentifier' in Excalibur, Roboto, 'InputConceptIdentifiers' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: -1039444163 in Excalibur, Roboto, 92 in Genesis.<br/>
		/// </remarks>
		BackInputUnion BackInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraPitchInput: 'InputConceptIdentifier' in Excalibur, Roboto, 'InputConceptIdentifiers' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 1725679497 in Excalibur, Roboto, 120 in Genesis.<br/>
		/// </remarks>
		CameraPitchInputUnion CameraPitchInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraYawInput: 'InputConceptIdentifier' in Excalibur, Roboto, 'InputConceptIdentifiers' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 1725679496 in Excalibur, Roboto, 121 in Genesis.<br/>
		/// </remarks>
		CameraYawInputUnion CameraYawInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
