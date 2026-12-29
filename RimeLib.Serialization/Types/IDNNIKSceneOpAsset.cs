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
	/// DNNIKSceneOpAsset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IDNNIKSceneOpAsset :
		ISceneOpAsset
	{
		/// <summary>
		/// The type of DNNIKSceneOpAsset.ChestRotationControl, which differs between games.
		/// </summary>
		/// <remarks>
		/// IChestRotationControlAsset: 'ChestRotationControlAsset' from FC25.<br/>
		/// Void: 'Void' from FC26.<br/>
		/// </remarks>
		public union ChestRotationControlUnion(IChestRotationControlAsset, Void);

		/// <remarks>
		/// PalmControl: 'PalmControlAsset' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { PalmDirection: { x: 0.0, y: 0.0, z: 0.0 }, PalmOffset: { x: 0.0, y: 0.0, z: 0.0 }, ForeArmWeight: 0.0, MaximumPalmAngle: 45.0, MaximumPalmInitAngle: 50.0, MaximumForeArmAngle: 45.0 } in FC25, FC26.<br/>
		/// </remarks>
		IPalmControlAsset PalmControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsEnabled: 'BoolAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IBoolAsset? IsEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActorId: 'IntegerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IIntegerAsset? ActorId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AiClockTickCount: 'IntegerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IIntegerAsset? AiClockTickCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DNNIKImpl: 'PointerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPointerAsset? DNNIKImpl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerAttachmentParams: 'PointerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPointerAsset? PlayerAttachmentParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableGKNetworkOverride: 'BoolAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IBoolAsset? EnableGKNetworkOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngleConstraints: 'DNNIKAngleConstraints[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IDNNIKAngleConstraints> AngleConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HingeConstraints: 'DNNIKHingeConstraints[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IDNNIKHingeConstraints> HingeConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModEffectorsByMoment: 'PointerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPointerAsset? ModEffectorsByMoment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NetworkSet: 'DNNIKNetworkSet' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IDNNIKNetworkSet? NetworkSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NetworkSetList: 'DNNIKNetworkSetList' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IDNNIKNetworkSetList? NetworkSetList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OptionalControl: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string OptionalControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseFullBodyDNN: 'BoolAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IBoolAsset? UseFullBodyDNN
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FunctionType: 'DNNIKFunctionType' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		DNNIKFunctionType FunctionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumIteration: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 10 in FC25, FC26.<br/>
		/// </remarks>
		int NumIteration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChestRotationControl: 'ChestRotationControlAsset' in FC25, 'Void' in FC26.<br/>
		/// Flags: Blittable in FC25, none in FC26.<br/>
		/// Default: { Spine2RotationWeight: 0.0, Spine1RotationWeight: 0.0, WaistRotationWeight: 0.0 } in FC25.<br/>
		/// </remarks>
		ChestRotationControlUnion ChestRotationControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LegControl: 'LegControlAsset' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { LegStretchMargin: 0.0001, LegDoubleJointMargin: 0.05 } in FC25, FC26.<br/>
		/// </remarks>
		ILegControlAsset LegControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseConstraints: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool UseConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
