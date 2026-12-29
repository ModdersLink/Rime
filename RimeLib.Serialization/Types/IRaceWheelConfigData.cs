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
	/// RaceWheelConfigData, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IRaceWheelConfigData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// WheelMaterialPairs: 'WheelMaterialPairs[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IWheelMaterialPairs> WheelMaterialPairs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Spring: 'SpringData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { AttachOffsetY: 0.0, Length: 0.2, VisualClipOffset: 0.0, ProgressiveStartRatio: 0.5, DisabledStrenghModifier: 0.5, Stiffness: 0.5, Damping: 0.1, ProgressiveExponent: 5.0 } in Excalibur, { Length: 0.2, Stiffness: 0.5, Damping: 0.1, ProgressiveStartRatio: 0.5, ProgressiveExponent: 5.0, VisualClipOffset: 0.0, AttachOffsetY: 0.0, DisabledStrenghModifier: 0.5 } in Genesis, Jupiter, { Damping: 0.1, Stiffness: 0.5, ProgressiveExponent: 5.0, VisualClipOffset: 0.0, DisabledStrenghModifier: 0.5, ProgressiveStartRatio: 0.5, AttachOffsetY: 0.0, Length: 0.2 } in Roboto.<br/>
		/// </remarks>
		ISpringData Spring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerDynoMaterialPair: 'MaterialDecl' in Excalibur, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Packed: 0 } in Excalibur, Roboto.<br/>
		/// </remarks>
		IMaterialDecl PlayerDynoMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteeringType: 'Int32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 1 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		int SteeringType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RimMaterialPair: 'MaterialDecl' in Excalibur, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Packed: 0 } in Excalibur, Roboto.<br/>
		/// </remarks>
		IMaterialDecl RimMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowToVisuallySteer: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: true in Excalibur.<br/>
		/// </remarks>
		bool AllowToVisuallySteer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationDirectionIndex: 'Int32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		int RotationDirectionIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteeringAngleIndex: 'Int32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 1 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		int SteeringAngleIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerGripMaterialPair: 'MaterialDecl' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { Packed: 0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		IMaterialDecl PlayerGripMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerSlipMaterialPair: 'MaterialDecl' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { Packed: 0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		IMaterialDecl PlayerSlipMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerRimMaterialPair: 'MaterialDecl' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { Packed: 0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		IMaterialDecl PlayerRimMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
