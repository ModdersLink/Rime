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
	/// AnimQualityEvaluatorSceneOpAsset, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IAnimQualityEvaluatorSceneOpAsset :
		ISceneOpAsset
	{
		/// <remarks>
		/// EvaluatorModels: 'AnimQualityEvaluatorMLModelAsset[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IAnimQualityEvaluatorMLModelAsset?> EvaluatorModels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputJoints: 'JointMapTemplateIDAsset[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IJointMapTemplateIDAsset?> InputJoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActorId: 'IntegerAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IIntegerAsset? ActorId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActorProperties: 'PointerAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IPointerAsset? ActorProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RefModelInd: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		uint RefModelInd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TestModelInd: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		uint TestModelInd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumFeaturesPerJoint: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 9 in FC26.<br/>
		/// </remarks>
		uint NumFeaturesPerJoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SampleRate: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 2.0 in FC26.<br/>
		/// </remarks>
		float SampleRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EWMAAlpha: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0.75 in FC26.<br/>
		/// </remarks>
		float EWMAAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationUnit: 'AnimEvaluatorUnit' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		AnimEvaluatorUnit AnimationUnit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayTestModelOutput: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool DisplayTestModelOutput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
